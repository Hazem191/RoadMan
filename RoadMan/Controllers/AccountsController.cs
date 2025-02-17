using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RoadMan.Dtos;
using RoadMan.Models;

[Route("api/[controller]")]
[ApiController]
public class AccountsController(
    ApplicationDbContext context,
    IConfiguration configuration,
    IHttpClientFactory httpClientFactory ) : ControllerBase
{
    #region Regular Authentication

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto model)
    {
        if (await context.Users.AnyAsync(u => u.Email == model.Email))
            return BadRequest("Email already exists");

        CreatePasswordHash(model.Password, out byte[] hash, out byte[] salt);

        var user = new User
        {
            Name = model.Name,
            Email = model.Email,
            PasswordHash = hash,
            PasswordSalt = salt,
            Photo = model.Photo,
            DateOfBirth = model.DateOfBirth
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return Ok(CreateToken(user));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto model)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);

        if (user == null || !VerifyPasswordHash(model.Password, user.PasswordHash, user.PasswordSalt))
            return Unauthorized("Invalid UserName or Password");

        return Ok(CreateToken(user));
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await context.Users.FindAsync(userId);

        if (user == null || !VerifyPasswordHash(model.OldPassword, user.PasswordHash, user.PasswordSalt))
            return Unauthorized("Invalid password");

        CreatePasswordHash(model.NewPassword, out byte[] hash, out byte[] salt);
        user.PasswordHash = hash;
        user.PasswordSalt = salt;

        await context.SaveChangesAsync();
        return Ok("Password changed successfully");
    }

    #endregion

    #region Google Authentication

    [HttpGet("google-login")]
    public IActionResult GoogleLogin()
    {
        var properties = new AuthenticationProperties { RedirectUri = "/api/accounts/google-callback" };
        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }

    [HttpGet("google-callback")]
    public async Task<IActionResult> GoogleCallback()
    {
        var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
        if (!result.Succeeded)
            return BadRequest("Google authentication failed");

        var claims = result.Principal.Identities
            .FirstOrDefault()?
            .Claims.ToList();

        var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        var googleId = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

        var user = await context.Users
            .FirstOrDefaultAsync(u => u.GoogleId == googleId || u.Email == email);

        if (user == null)
        {
            user = new User
            {
                Name = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value ?? "Google User",
                Email = email!,
                GoogleId = googleId,
                Photo = claims.FirstOrDefault(c => c.Type == "picture")?.Value ?? ""
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();
        }

        return Ok(CreateToken(user));
    }

    #endregion

    #region JWT Helpers

    private string CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserID.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email),
            new("photo", user.Photo)
        };

        // Add roles if you have them
        // claims.AddRange(user.Roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(configuration.GetValue<int>("Jwt:ExpiryInMinutes")),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    #endregion

    #region Password Helpers

    private static void CreatePasswordHash(string password, out byte[] hash, out byte[] salt)
    {
        using var hmac = new HMACSHA512();
        salt = hmac.Key;
        hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
    }

    private static bool VerifyPasswordHash(string password, byte[] hash, byte[] salt)
    {
        using var hmac = new HMACSHA512(salt);
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        return computedHash.SequenceEqual(hash);
    }

    #endregion
}

#region DTO Classes



#endregion