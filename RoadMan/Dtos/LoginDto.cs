using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos
{
    public record LoginDto
    {
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}