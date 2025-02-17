using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos
{
    public class AdminDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }
    }
}
