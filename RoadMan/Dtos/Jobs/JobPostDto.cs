using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.Jobs
{
    public class JobPostDto
    {
        public int? JobID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

    }
}
