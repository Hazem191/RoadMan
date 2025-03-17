using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.User_Assignments.Assignments
{
    public class UserAssignment
    {
        [Key]
        public int UserAssignmentID { get; set; }

        public int UserID { get; set; }
        public User User { get; set; }

        public int AssignmentID { get; set; }
        public Assignment Assignment { get; set; }

        [Required]
        public bool IsCompleted { get; set; } = false;

        public DateTime? CompletionDate { get; set; }

        [Required]
        public string SubmissionStatus { get; set; } = "Not Submitted"; // ✅ توضيح حالة التقديم
    }
}
