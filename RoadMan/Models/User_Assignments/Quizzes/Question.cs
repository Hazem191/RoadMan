using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoadMan.Models.User_Assignments.Quizzes
{
    public class Question
    {
        [Key]
        public int QuestionID { get; set; }

        [Required]
        public string QuestionText { get; set; } = string.Empty; // 👈 نص السؤال

        public string Description { get; set; } = string.Empty; // 👈 وصف إضافي (اختياري)

        [Required]
        public List<string> Options { get; set; } = new(); // 👈 قائمة بالاختيارات

        [Required]
        public int CorrectAnswerIndex { get; set; } // 👈 رقم الإجابة الصحيحة في الـ Options

        [ForeignKey("Quiz")]
        public int QuizID { get; set; }
        public Quiz Quiz { get; set; } = null!;
    }
}
