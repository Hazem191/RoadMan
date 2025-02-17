using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos
{
    public class ResetPasswordDto
    {
        [Required]
        public string OTP { get; set; } = null!;

        [Required]
        public string Email { get; set; } = null!;

        [Required]
        public string NewPassword { get; set; } = null!;
    }
}