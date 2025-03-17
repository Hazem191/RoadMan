using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.Progress
{
    public class ProgressPostDto
    {
        public int UserID { get; set; }

        [Required]
        public bool CompletionStatus { get; set; }

        [Range(0, 100)]
        public int ProgressPercentage { get; set; }
    }
}
