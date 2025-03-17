using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.User_Assignments.Assignments
{
    public class Assignment
    {
        [Key]
        public int AssignmentID { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime DueDate { get; set; }

        public int TrackID { get; set; }
        public Track Track { get; set; }

        public ICollection<UserAssignment> UserAssignments { get; set; } = new List<UserAssignment>();
    }
}
