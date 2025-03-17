using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.User_Assignments.Assignments
{
    public class AssignmentProgress
    {
        [Key]
        public int AssignmentProgressID { get; set; }

        public int UserID { get; set; }
        public User User { get; set; }

        public int AssignmentID { get; set; }
        public Assignment Assignment { get; set; }

        [Range(0, 100)]
        public int ProgressPercentage { get; set; } = 0;
    }
}
