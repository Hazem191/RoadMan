using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RoadMan.Dtos.Admin;
using RoadMan.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[Route("api/[controller]")]
[ApiController]
public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _config;

    public AdminController(ApplicationDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // استرجاع جميع الإداريين (محتاج توكن)
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Admin>>> GetAdmins()
    {
       var admins=  await _context.Admins.ToListAsync();

        return Ok(admins);
    }

    // تسجيل أدمن جديد (بدون توكن)
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<object>> CreateAdmin(AdminRegisterDto adminDto)
    {
        // التأكد من عدم وجود إيميل مسجل بالفعل
        if (await _context.Admins.AnyAsync(a => a.Email == adminDto.Email))
            return BadRequest("This email is already in use.");

        // تشفير كلمة المرور
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(adminDto.Password);
        var admin = new Admin
        {
            Name = adminDto.Name,
            Email = adminDto.Email,
            PasswordHash = hashedPassword
        };

        _context.Admins.Add(admin);
        await _context.SaveChangesAsync();

        // إنشاء التوكن للأدمن الجديد
        var token = GenerateJwtToken(admin);

        return Ok(new
        {
            message = "Admin created successfully",
            token
        });
    }

    private string GenerateJwtToken(Admin admin)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]); // المفتاح من appsettings.json

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, admin.AdminID.ToString()),
                new Claim(ClaimTypes.Email, admin.Email),
                new Claim(ClaimTypes.Role, "Admin") // تحديد الدور
            }),
            Expires = DateTime.UtcNow.AddHours(2),
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
