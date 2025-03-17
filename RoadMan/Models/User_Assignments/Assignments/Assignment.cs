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
        public string SubmissionUrl { get; set; } = string.Empty; // ✅ رابط تقديم الحل

        [Required]
        public bool FileUploadRequired { get; set; } = false; // ✅ هل مطلوب رفع ملف؟

        public int TrackID { get; set; }
        public Track Track { get; set; }

        public ICollection<UserAssignment> UserAssignments { get; set; } = new List<UserAssignment>();
    }
}
