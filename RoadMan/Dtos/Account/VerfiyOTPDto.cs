using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.Account
{
    public class VerfiyOTPDto
    {

        [Required]
        public string Email { get; set; } = null!;

        [Required]
        public string OTP { get; set; } = null!;
    }
}
