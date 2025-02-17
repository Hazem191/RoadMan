using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos
{
    public class RegisterDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;

        [Required]
        public string Photo { get; set; } = null!;

        public DateTime DateOfBirth { get; set; }
    }
}