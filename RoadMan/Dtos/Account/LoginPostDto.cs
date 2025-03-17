using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.Account
{
    public record LoginPostDto
    {
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "Password must be at least 8 characters long, contain at least one uppercase letter," +
            " one lowercase letter, one number, and one special character.")]
        public string Password { get; set; } = string.Empty;
    }
}