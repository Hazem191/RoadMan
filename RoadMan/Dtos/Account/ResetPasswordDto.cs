using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.Account
{
    public class ResetPasswordDto
    {
        [Required]
        public string OTP { get; set; } = null!;

        [Required]
        public string Email { get; set; } = null!;

        [Required]
        public string NewPassword { get; set; } = null!;

        [Required]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = null!;
    }
}