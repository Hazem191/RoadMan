using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.User_Assignments.Quizzes
{
    public class QuizProgress
    {
        [Key]
        public int ProgressID { get; set; }

        public int UserID { get; set; }
        public User User { get; set; }

        public int TrackID { get; set; }
        public Track Track { get; set; }

        public int CompletedLessons { get; set; } // 👈 عدد الدروس اللي خلصها المستخدم
    }
}
