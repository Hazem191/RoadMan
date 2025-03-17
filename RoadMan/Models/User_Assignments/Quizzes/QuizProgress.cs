using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoadMan.Models.User_Assignments.Quizzes
{
    public class QuizProgress
    {
        [Key]
        public int ProgressID { get; set; }

        [ForeignKey("User")]
        public int UserID { get; set; }
        public User User { get; set; } = null!;

        [ForeignKey("Track")]
        public int TrackID { get; set; }
        public Track Track { get; set; } = null!;

        public int CompletedLessons { get; set; } // 👈 عدد الدروس المكتملة

        public string ProgressStatus { get; set; } = "Not Started"; // 👈 (Not Started, In Progress, Completed)

        public int? QuizID { get; set; } // 👈 الكويز المرتبط بالمستوى الحالي
        public Quiz? Quiz { get; set; }

        public int? UserScore { get; set; } // 👈 درجة المستخدم في الكويز (null لو لم يحل الكويز بعد)
    }
}
