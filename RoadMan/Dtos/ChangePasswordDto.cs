using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos
{
    public class ChangePasswordDto
    {
        public string OldPassword { get; set; } = null!;
        [Required]
        public string NewPassword { get; set; } = null!;
    }
}
