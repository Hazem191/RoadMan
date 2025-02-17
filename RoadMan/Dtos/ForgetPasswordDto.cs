using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos
{
    public class ForgetPasswordDto
    {
        [Required]
        public string Email { get; set; } = null!;
    }
}