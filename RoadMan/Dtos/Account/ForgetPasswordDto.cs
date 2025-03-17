using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.Account
{
    public class ForgetPasswordDto
    {
        [Required]
        public string Email { get; set; } = null!;
    }
}