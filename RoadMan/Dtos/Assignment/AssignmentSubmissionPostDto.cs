using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.Assignment
{
    public class AssignmentSubmissionPostDto
    {
        [Required]
        public int AssignmentID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        public string SubmissionContent { get; set; }

        public DateTime SubmissionDate { get; set; } = DateTime.UtcNow;
    }
}
