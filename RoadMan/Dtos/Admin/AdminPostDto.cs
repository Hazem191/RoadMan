using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.Admin
{
    public class AdminPostDto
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
