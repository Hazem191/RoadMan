using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.Account
{
    public class RegisterPostDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; } = null!;

        [Required]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "Password must be at least 8 characters long, contain at least one uppercase letter," +
            " one lowercase letter, one number, and one special character.")]
        public string Password { get; set; } = null!;

        [Required]
        public string Photo { get; set; } = null!;

        public DateTime DateOfBirth { get; set; }
    }
}