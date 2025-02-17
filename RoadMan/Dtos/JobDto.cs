using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos
{
    public class JobDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

    }
}
