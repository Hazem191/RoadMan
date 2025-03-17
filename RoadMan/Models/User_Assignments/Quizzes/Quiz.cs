using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.User_Assignments.Quizzes
{
    public class Quiz
    {
        [Key]
        public int QuizID { get; set; }

        [Required]
        public string Title { get; set; }

        public int LessonThreshold { get; set; } // 👈 عدد الدروس المطلوبة قبل ظهور الكويز

        public int TrackID { get; set; }
        public Track Track { get; set; }

        public ICollection<Question> Questions { get; set; } // 👈 الأسئلة المرتبطة بالكويز

    }
}
