using RoadMan.Models.Ai;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoadMan.Models.User_Assignments.Quizzes
{
    public class Quiz
    {
        [Key]
        public int QuizID { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Url { get; set; } = string.Empty; // رابط الاختبار

        public int LessonThreshold { get; set; } // عدد الدروس المطلوبة قبل ظهور الكويز

        [ForeignKey("Recommendation")]
        public int RecommendationID { get; set; }
        public Recommendation Recommendation { get; set; } = null!;

        public ICollection<Question> Questions { get; set; } = new List<Question>(); // الأسئلة المرتبطة بالكويز
    }
}
