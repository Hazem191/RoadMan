using Mailjet.Client;
using Mailjet.Client.Resources;
using Mailjet.Client.TransactionalEmails;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RoadMan.Dtos.Account;
using RoadMan.Dtos.Recommendations.Response;
using RoadMan.Dtos.User;
using RoadMan.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

[Route("api/[controller]")]
[ApiController]
public class AccountsController(ApplicationDbContext context, IConfiguration configuration, ILogger<AccountsController> logger) : ControllerBase
{
    #region Regular Authentication

    [Authorize]
    [HttpGet("get-user-info")]
    public async Task<IActionResult> GetUserInformation()
    {
        try
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return BadRequest("Invalid User ID.");
            }

            var user = await context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            string? base64Image = null;

            if (!string.IsNullOrEmpty(user.Photo))
            {
                var fullPath = Path.Combine(Directory.GetCurrentDirectory(), user.Photo!);

                if (!System.IO.File.Exists(fullPath))
                {
                    fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", user.Photo!);
                }
                if (System.IO.File.Exists(fullPath))
                {
                    var bytes = await System.IO.File.ReadAllBytesAsync(fullPath);
                    var extension = Path.GetExtension(user.Photo).ToLowerInvariant().Replace(".", "");
                    base64Image = $"data:image/{extension};base64,{Convert.ToBase64String(bytes)}";
                }
            }

            var response = new UserInfoDto
            {
                UserID=user.UserID,
                Name = user.Name,
                Email=user.Email,
                Photo = string.IsNullOrEmpty(user.Photo) ? null : $"{Request.Scheme}://{Request.Host}/{user.Photo}",
                PhotoBase64 = base64Image,
                DateOfBirth = user.DateOfBirth
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetUserInformation");
            return StatusCode(500, "An unexpected error occurred.");
        }
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterPostDto model)
    {
        try
        {
            logger.LogInformation("{Context}:: Init : {@Params}", nameof(Register), model.Email);

            if (await context.Users.AnyAsync(u => u.Email == model.Email))
                return BadRequest("Email already exists");

            var otp = RandomNumberGenerator.GetInt32(1000000).ToString("D6");

            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                EmailVerificationOTP = otp,
                EmailVerificationOTPExpiry = DateTime.UtcNow.AddMinutes(10),
                IsEmailVerified = false
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();

            var client = new MailjetClient(configuration["Mailjet:ApiKey"], configuration["Mailjet:ApiSecret"]);

            var email = new TransactionalEmailBuilder()
                .WithTemplateId(7144768)
                .WithFrom(new SendContact("hazem.aldriny@gmail.com", "RoadMan App"))
                .WithTo(new SendContact(model.Email, model.Name))
                .WithTemplateLanguage(true)
                .WithSubject("Verify your email")
                .WithVariables(new Dictionary<string, object>
                {
                     { "name", model.Name },
                     { "otp", otp }
                })
                .Build();

            var response = await client.SendTransactionalEmailAsync(email);

            if (response.Messages.Length == 0 || response.Messages.All(m => m.Status != "success"))
            {
                var error = response.Messages.FirstOrDefault()?.Errors?.FirstOrDefault()?.ErrorMessage ?? "Unknown Mailjet error";
                logger.LogError("Mailjet Error: {Error}", error); 
                return BadRequest($"Failed to send verification email: {error}");
            }


            return Ok("Registration successful. Please check your email to verify your account. Your code is 6 numbers long..");


        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{Context}:: Error", nameof(Register));

            return BadRequest(ex.Message);
        }
    }

    [HttpPost("verify-email")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailDto model)
    {
        var user = await context.Users.SingleOrDefaultAsync(u => u.Email == model.Email);
        if (user == null)
            return NotFound("User not found");

        if (user.IsEmailVerified)
            return BadRequest("Email already verified");

        if (user.EmailVerificationOTP != model.OTP)
            return BadRequest("Invalid verification code");

        // Email verified successfully
        user.IsEmailVerified = true;

        context.Users.Update(user);
        await context.SaveChangesAsync();

        // Generate JWT + Refresh Token
        var token = GenerateJwtToken(user);
        var refreshToken = await GenerateRefreshTokenAsync(user);

        return Ok(new
        {
            Token = token,
            RefreshToken = refreshToken
        });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginPostDto model)
    {
        try
        {
            logger.LogInformation("{Context}:: Init : {@Params}", nameof(Login), model.Email);

            var user = await context.Users.SingleOrDefaultAsync(u => u.Email == model.Email);

            if (user == null)
                return Unauthorized("Invalid UserName");
            else if (!BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
                return Unauthorized("Invalid Password");

            var token = GenerateJwtToken(user);
            var refreshToken = await GenerateRefreshTokenAsync(user);

            return Ok(new { Token = token, RefreshToken = refreshToken });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{Context}:: Error", nameof(Login));

            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpPost("sign-out")]
    public async Task<IActionResult> Signout()
    {
        try
        {
            logger.LogInformation("{Context}::  ", nameof(Signout));

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await context.Users.FindAsync(userId);

            if (user == null)
                return BadRequest("User not found");

            // Invalidate the refresh token
            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;

            await context.SaveChangesAsync();

            return Ok("Signed out successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{Context}:: Error", nameof(Signout));

            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpPut("update-profile")]
    public async Task<IActionResult> UpdateProfile(
  [FromForm] UpdateProfileDto model,
  IFormFile? photo)
    {
        try
        {
            logger.LogInformation("{Context}:: UpdateProfile started with data: {@Model}", nameof(UpdateProfile), model);

            // استخراج userId من التوكن
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return BadRequest("Invalid User ID.");
            }

            var user = await context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            // تحديث البيانات الأساسية
            user.Name = model.Name;
            user.DateOfBirth = model.DateOfBirth;

            string? base64Image = null;
            string? imageUrl = null;

            // معالجة الصورة (لو موجودة)
            if (photo != null && photo.Length > 0)
            {
                // التحقق من النوع
                if (!photo.ContentType.StartsWith("image/"))
                    return BadRequest("File is not a valid image.");

                // التحقق من الامتداد
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                    return BadRequest("Only jpg, jpeg, png, gif, and webp files are allowed.");

                // التحقق من الحجم
                const long maxFileSize = 2 * 1024 * 1024; // 2MB
                if (photo.Length > maxFileSize)
                    return BadRequest("Image must not exceed 2MB.");

                // حذف الصورة القديمة إن وجدت
                if (!string.IsNullOrEmpty(user.Photo))
                {
                    var oldPath = Path.Combine("wwwroot", user.Photo.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                // تجهيز المسار
                var fileName = $"user_{user.UserID}_{DateTime.UtcNow.Ticks}{extension}";
                var folderPath = Path.Combine("wwwroot", "uploads", "users");
                var fullPath = Path.Combine(folderPath, fileName);

                // إنشاء المجلد لو مش موجود
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // حفظ الصورة
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await photo.CopyToAsync(stream);
                }

                // تحويل الصورة لـ base64
                byte[] imageBytes = await System.IO.File.ReadAllBytesAsync(fullPath);
                base64Image = $"data:{photo.ContentType};base64,{Convert.ToBase64String(imageBytes)}";

                // حفظ المسار النسبي في الداتا بيز
                user.Photo = $"uploads/users/{fileName}";

                // إعداد الرابط الكامل للصورة
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                imageUrl = $"{baseUrl}/{user.Photo}";
            }

            await context.SaveChangesAsync();

            return Ok(new
            {
                user.Name,
                PhotoUrl = imageUrl ?? $"{Request.Scheme}://{Request.Host}/{user.Photo}",
                Base64 = base64Image,
                DateOfBirth = user.DateOfBirth?.ToString("yyyy-MM-dd")
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in UpdateProfile");
            return StatusCode(500, "An unexpected error occurred.");
        }
    }




    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto model)
    {
        try
        {
            logger.LogInformation("{Context}:: Init : {@Params}", nameof(RefreshToken), model);

            var principal = GetPrincipalFromExpiredToken(model.AccessToken);
            var userId = int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var user = await context.Users.FindAsync(userId);
            if (user == null || user.RefreshToken != model.RefreshToken || user.RefreshTokenExpiry < DateTime.UtcNow)
                return BadRequest("Invalid refresh token");

            var newToken = GenerateJwtToken(user);
            var refreshToken = await GenerateRefreshTokenAsync(user);

            return Ok(new { Token = newToken, RefreshToken = refreshToken });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{Context}:: Error", nameof(RefreshToken));

            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
    {
        try
        {
            logger.LogInformation("{Context}:: Init : {@Params}", nameof(ChangePassword), model);

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return BadRequest("User ID claim is missing.");
            }

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return BadRequest("Invalid User ID.");
            }

            var user = await context.Users.FindAsync(userId);
            if (user == null)
            {
                return BadRequest("User not found.");
            }

            if (!BCrypt.Net.BCrypt.Verify(model.OldPassword, user.PasswordHash))
            {
                return BadRequest("Invalid old password.");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            await context.SaveChangesAsync();

            return Ok("Password changed successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{Context}:: Error", nameof(ChangePassword));

            Console.WriteLine($"Error: {ex.Message}");
            return BadRequest("An error occurred while changing the password.");
        }
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgetPasswordDto model)
    {
        try
        {
            logger.LogInformation("{Context}:: Init : {@Params}", nameof(ForgotPassword), model);

            var user = await context.Users.SingleOrDefaultAsync(u => u.Email == model.Email);
            if (user == null)
            {
                logger.LogWarning("{Context}:: User not found with email: {Email}", nameof(ForgotPassword), model.Email);
                return BadRequest("No user associated with this email.");
            }

            var otp = RandomNumberGenerator.GetInt32(1000000).ToString("D6");

            user.PasswordResetOTP = otp;
            user.PasswordResetOTPExpiry = DateTime.UtcNow.AddMinutes(10);
            await context.SaveChangesAsync();

            var client = new MailjetClient(configuration["Mailjet:ApiKey"], configuration["Mailjet:ApiSecret"]);

            var email = new TransactionalEmailBuilder()
                .WithTemplateId(7144858) // ✅ Template ID for reset password
                .WithFrom(new SendContact("hazem.aldriny@gmail.com", "RoadMan App"))
                .WithTo(new SendContact(user.Email, user.Name ?? "User"))
                .WithTemplateLanguage(true)
                .WithSubject("Reset Your Password")
                .WithVariables(new Dictionary<string, object>
                {
                { "name", user.Name ?? "User" },
                { "otp", otp }
                })
                .Build();

            var response = await client.SendTransactionalEmailAsync(email);

            if (response.Messages.Length == 0 || response.Messages.All(c => c.Status != "success"))
            {
                var errorMsg = response.Messages.FirstOrDefault()?.Errors?.FirstOrDefault()?.ErrorMessage ?? "Unknown error";
                logger.LogError("Failed to send reset email: {Error}", errorMsg);
                return BadRequest("Failed to send reset email.");
            }

            return Ok("Password reset code sent to your email.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{Context}:: Error", nameof(ForgotPassword));
            return BadRequest("Something went wrong. Please try again.");
        }
    }


    [HttpPost("verify-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyOtp([FromBody] VerfiyOTPDto model)
    {
        var user = await context.Users.SingleOrDefaultAsync(u => u.Email == model.Email);
        if (user == null)
            return BadRequest("User not found");

        if (user.PasswordResetOTP != model.OTP || user.PasswordResetOTPExpiry < DateTime.UtcNow)
            return BadRequest("Invalid or expired OTP");

        return Ok("OTP verified");
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto model)
    {
        var user = await context.Users
            .SingleOrDefaultAsync(u => u.Email == model.Email);

        if (user == null)
            return BadRequest("user not Found");

        if (user.PasswordResetOTP != model.OTP || user.PasswordResetOTPExpiry < DateTime.UtcNow)
            return BadRequest("Invalid OTP");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
        user.PasswordResetOTP = null;
        user.RefreshTokenExpiry = null;

        await context.SaveChangesAsync();

        return Ok("Password reset successfully");
    }

    #endregion Regular Authentication

    #region Google Authentication

    [HttpPost("google-login")]
    [AllowAnonymous]
    public async Task<IActionResult> GoogleLogin([FromBody] GoogleTokenRequest request)
    {
        try
        {
            logger.LogInformation("{Context}:: Init : {@Params}", nameof(GoogleLogin), request);

            // 1. Validate token using JwtSecurityTokenHandler
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadToken(request.Token) as JwtSecurityToken; ;

            if (jwtToken == null)
            {
                return BadRequest(new { Error = "invalid_token", Message = "Token format is invalid" });
            }

            // 2. Extract claims from the token
            var claims = jwtToken.Claims.ToDictionary(c => c.Type, c => c.Value);

            // Required claims
            var email = claims.GetValueOrDefault("email");
            var googleId = claims.GetValueOrDefault("sub");
            var name = claims.GetValueOrDefault("name");
            var givenName = claims.GetValueOrDefault("given_name");
            var familyName = claims.GetValueOrDefault("family_name");
            var picture = claims.GetValueOrDefault("picture");
            var emailVerified = claims.GetValueOrDefault("email_verified") == "true";

            // 3. Validate required claims
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(googleId))
                return BadRequest(new { Error = "invalid_token", Message = "Missing required claims in token" });

            // 4. Process user picture
            picture = ProcessGooglePictureUrl(picture!);

            // 5. Get best available name from claims
            var bestName = GetBestAvailableName(name!, givenName!, familyName!, email);

            // 6. Find or create user
            var existingUser = await context.Users
                .FirstOrDefaultAsync(u => u.Email == email || u.GoogleId == googleId);

            if (existingUser == null)
            {
                var newUser = new User
                {
                    Name = bestName,
                    Email = email,
                    GoogleId = googleId,
                    IsEmailVerified = emailVerified,
                    Photo = picture,
                    PasswordHash = string.Empty,
                };

                context.Users.Add(newUser);
                await context.SaveChangesAsync();

                return await GenerateAuthResponse(newUser, isNewUser: true);
            }

            // Handle existing user cases
            if (existingUser.GoogleId == googleId)
            {
                if (ShouldUpdateUserInfo(existingUser, bestName, picture!))
                {
                    existingUser.Name = bestName;
                    existingUser.Photo = picture;
                    existingUser.IsEmailVerified = emailVerified;
                    context.Users.Update(existingUser);
                    await context.SaveChangesAsync();
                }

                return await GenerateAuthResponse(existingUser, isNewUser: false);
            }

            if (string.IsNullOrEmpty(existingUser.GoogleId) && !string.IsNullOrEmpty(existingUser.PasswordHash))
            {
                existingUser.GoogleId = googleId;
                existingUser.IsEmailVerified = true;
                existingUser.Photo = !string.IsNullOrEmpty(picture) ? picture : existingUser.Photo;
                context.Users.Update(existingUser);
                await context.SaveChangesAsync();

                return await GenerateAuthResponse(existingUser, isNewUser: false);
            }

            return Conflict(new
            {
                Error = "account_conflict",
                Message = "This email is already associated with another account",
                ResolutionOptions = new[] { "Try different login method", "Contact support" }
            });
        }
        catch (SecurityTokenException ex)
        {
            logger.LogError(ex, "{Context}:: Error", nameof(GoogleLogin));

            return Unauthorized(new
            {
                Error = "invalid_token",
                Message = ex.Message,
                DocumentationUrl = "/docs/auth/errors"
            });
        }
        catch (DbUpdateException ex)
        {
            return HandleDatabaseError(ex);
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                Error = "server_error",
                Message = "An unexpected error occurred",
                ReferenceId = Guid.NewGuid().ToString()
            });
        }
    }
    #region GoogleHeplerMethods
    private string GetBestAvailableName(string name, string givenName, string familyName, string email)
    {
        if (!string.IsNullOrEmpty(name) && name.Trim() != "")
            return name.Trim();

        var combinedName = $"{givenName?.Trim()} {familyName?.Trim()}".Trim();
        if (!string.IsNullOrEmpty(combinedName))
            return combinedName;

        if (!string.IsNullOrEmpty(email))
        {
            var atIndex = email.IndexOf('@');
            return atIndex > 0 ? email.Substring(0, atIndex) : email;
        }

        return "User";
    }

    private bool ShouldUpdateUserInfo(User user, string newName, string newPhoto)
    {
        bool nameChanged = !string.IsNullOrEmpty(newName) &&
                          (string.IsNullOrEmpty(user.Name) || user.Name != newName);

        bool photoChanged = !string.IsNullOrEmpty(newPhoto) &&
                           (string.IsNullOrEmpty(user.Photo) || user.Photo != newPhoto);

        return nameChanged || photoChanged;
    }

    private async Task<IActionResult> GenerateAuthResponse(User user, bool isNewUser)
    {
        var token = GenerateJwtToken(user);
        var refreshToken = await GenerateRefreshTokenAsync(user);

        string photoUrl = !string.IsNullOrEmpty(user.Photo)
        ? user.Photo
        : $"{Request.Scheme}://{Request.Host}/images/default-profile.png";

        return Ok(new AuthResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            User = new UserAuthInfoDto
            {
                Id = user.UserID,
                Name = user.Name ?? "User",
                Email = user.Email,
                PhotoUrl = photoUrl
            },
            Metadata = new AuthMetadataDto
            {
                IsNewUser = isNewUser,
                FirstLogin = isNewUser ? DateTime.UtcNow : null
            }
        });
    }

    private string? ProcessGooglePictureUrl(string pictureUrl)
    {
        if (string.IsNullOrEmpty(pictureUrl))
        {
            return null;
        }

        // Ensure HTTPS for Google images
        if (pictureUrl.StartsWith("http://lh3.googleusercontent.com/"))
        {
            pictureUrl = pictureUrl.Replace("http://", "https://");
        }

        // Add size parameter if missing (96x96 pixels)
        if (pictureUrl.StartsWith("https://lh3.googleusercontent.com/") &&
            !pictureUrl.Contains("=s") &&
            !pictureUrl.Contains("?"))
        {
            pictureUrl += "=s96-c";
        }

        return pictureUrl;
    }

    private IActionResult HandleDatabaseError(DbUpdateException ex)
    {
        var error = ex.InnerException?.Message ?? ex.Message;

        if (error.Contains("IX_Users_Email"))
            return Conflict(new { Error = "email_exists", Message = "Email already registered" });

        if (error.Contains("IX_Users_GoogleId"))
            return Conflict(new { Error = "google_id_exists", Message = "Google account already linked" });

        return StatusCode(500, new
        {
            Error = "database_error",
            Message = "Could not save user data",
            Details = error
        });
    }
    #endregion GoogleHeplerMethods

    #endregion Google Authentication 

    #region check-questionnaire-answered
    [Authorize]
    [HttpGet("check-questionnaire-answered")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> IsUserAnswerQuestionnaire(CancellationToken cancellationToken = default)
    {
        try
        {
            logger.LogInformation("{Context}", nameof(IsUserAnswerQuestionnaire));

            var user = await GetUserAsync();

            // التحقق من وجود أي إجابات للمستخدم في جدول UserQuestionnaireAnswers
            var hasAnswered = await context.UserQuestionnaireAnswers
                .Where(a => a.UserId == user.UserID)
                .AnyAsync(cancellationToken);

            return Ok(new
            {
                status = true,
                message = "Successfully checked if user answered questionnaire",
                data = new { hasAnswered }
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{Context}:: Error", nameof(IsUserAnswerQuestionnaire));

            return BadRequest(new ProblemDetails
            {
                Title = "Error checking questionnaire status",
                Detail = ex.Message
            });
        }
    }


    private async Task<User> GetUserAsync()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim))
            throw new Exception("User ID claim is missing.");

        if (!int.TryParse(userIdClaim, out var userId))
            throw new Exception("Invalid User ID.");

        var user = await context.Users.FindAsync(userId);

        return user ?? throw new Exception("User not found.");
    }
    #endregion check-questionnaire-answered

    #region JWT Helpers

    private string GenerateJwtToken(User user)
    {
        var claims = new List<Claim>
        {
        new(ClaimTypes.NameIdentifier, user.UserID.ToString()),
        new(ClaimTypes.Name, user.Name),
        new(ClaimTypes.Email, user.Email)
        };

        if (!string.IsNullOrEmpty(user.GoogleId))
        {
            claims.Add(new Claim("GoogleId", user.GoogleId));
        }
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(configuration.GetValue<int>("Jwt:DurationInMinutes")),
            signingCredentials: creds
        );
        Console.WriteLine($"Generated Token Claims: {string.Join(", ", claims.Select(c => $"{c.Type}: {c.Value}"))}");

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private async Task<string> GenerateRefreshTokenAsync(User user)
    {
        user.RefreshToken = Guid.NewGuid().ToString();
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(14);
        await context.SaveChangesAsync();
        return user.RefreshToken;
    }

    private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)),
            ValidateLifetime = false
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
        if (securityToken is not JwtSecurityToken jwtSecurityToken ||
            !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha512Signature, StringComparison.InvariantCultureIgnoreCase))
            throw new SecurityTokenException("Invalid token");

        return principal;
    }

    #endregion JWT Helpers
}