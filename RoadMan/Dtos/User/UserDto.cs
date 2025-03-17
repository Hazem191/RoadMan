using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.User
{
    public class UserDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        [StringLength(64)]
        public string PasswordSalt { get; set; }
    }
}
