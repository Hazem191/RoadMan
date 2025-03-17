using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.Assignment
{
    public class AssignmentPostDto
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime Deadline { get; set; }

        public int UserID { get; set; }
    }
}
