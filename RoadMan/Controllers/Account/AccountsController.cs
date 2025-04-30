using Mailjet.Client;
using Mailjet.Client.TransactionalEmails;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RoadMan.Dtos.Account;
using RoadMan.Dtos.User;
using RoadMan.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

[Route("api/[controller]")]
[ApiController]
public class AccountsController(ApplicationDbContext context, IConfiguration configuration) : ControllerBase
{
    #region Regular Authentication

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterPostDto model)
    {
        try
        {
            if (await context.Users.AnyAsync(u => u.Email == model.Email))
                return BadRequest("Email already exists");

            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password)
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();

            var token = GenerateJwtToken(user);
            var refreshToken = await GenerateRefreshTokenAsync(user);

            return Ok(new { Token = token, RefreshToken = refreshToken });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginPostDto model)
    {
        try
        {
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
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpPost("sign-out")]
    public async Task<IActionResult> SignOut()
    {
        try
        {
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
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto model)
    {
        try
        {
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
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
    {
        try
        {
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
            var user = await context.Users.SingleOrDefaultAsync(u => u.Email == model.Email);
            if (user == null)
                return BadRequest("User not found");

            var otp = RandomNumberGenerator.GetInt32(1000000).ToString("D6");

            user.PasswordResetOTP = otp;
            user.PasswordResetOTPExpiry = DateTime.UtcNow.AddMinutes(10);
            await context.SaveChangesAsync();

            var client = new MailjetClient(configuration["Mailjet:ApiKey"], configuration["Mailjet:ApiSecret"]);

            // construct your email with builder
            var email = new TransactionalEmailBuilder()
                   .WithFrom(new SendContact("hazem.aldriny@gmail.com"))
                   .WithTo(new SendContact(model.Email))
                   .WithSubject("Password Reset OTP")
                   .WithHtmlPart($"Please use this OTP: '{otp}' To reset your password")
                   .Build();

            // invoke API to send email
            var response = await client.SendTransactionalEmailAsync(email);

            if (response.Messages.Length == 0 || response.Messages.All(c => c.Status != "success"))
                return BadRequest("Mail Error");

            return Ok("Reest mail sent Successfully");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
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

    [HttpGet("google-login")]
    public IActionResult Login()
    {
        var authenticationProperties = new AuthenticationProperties
        {
            RedirectUri = Url.Action("GoogleCallback")
        };
        return Challenge(authenticationProperties, GoogleDefaults.AuthenticationScheme);
    }

    [HttpGet("google-callback")]
    public async Task<IActionResult> GoogleCallback()
    {
        var authenticateResult = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);

        if (!authenticateResult.Succeeded)
        {
            Console.WriteLine($"Authentication failed: {authenticateResult.Failure?.Message}");
            return BadRequest("Google authentication failed.");
        }

        var claims = authenticateResult.Principal?.Identities.FirstOrDefault()?.Claims
            .Select(c => new { c.Type, c.Value }).ToList();

        var email = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        var name = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
        var photo = claims?.FirstOrDefault(c => c.Type == "picture")?.Value;
        var googleId = claims?.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(googleId))
            return BadRequest("Google authentication failed.");

        // البحث عن المستخدم في قاعدة البيانات
        var user = await context.Users.SingleOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            // تسجيل المستخدم الجديد في قاعدة البيانات
            user = new User
            {
                Name = name ?? "Google User",
                Email = email,
                Photo = photo ?? "https://via.placeholder.com/150",
                GoogleId = googleId,
                DateOfBirth = DateTime.UtcNow, // تعيين تاريخ افتراضي، يفضل تغييره لاحقًا
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();
        }

        var token = GenerateJwtToken(user);
        return Ok(new { Token = token });
    }

    #endregion Google Authentication

    #region JWT Helpers

    private string GenerateJwtToken(User user)
    {
        var claims = new List<Claim>
        {
        new(ClaimTypes.NameIdentifier, user.UserID.ToString()), // المفروض رقم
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
            expires: DateTime.UtcNow.AddMinutes(configuration.GetValue<int>("Jwt:ExpiryInMinutes")),
            signingCredentials: creds
        );
        Console.WriteLine($"Generated Token Claims: {string.Join(", ", claims.Select(c => $"{c.Type}: {c.Value}"))}");

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateJwtTokenEmail(string email)
    {
        var key = Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!);
        var claims = new[]
        {
            new Claim(ClaimTypes.Email, email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private async Task<string> GenerateRefreshTokenAsync(User user)
    {
        user.RefreshToken = Guid.NewGuid().ToString();
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(1);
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
            !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            throw new SecurityTokenException("Invalid token");

        return principal;
    }

    #endregion JWT Helpers
}