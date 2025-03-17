using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.User_Assignments.Quizzes
{
    public class Question
    {
        [Key]
        public int QuestionID { get; set; }

        [Required]
        public string QuestionText { get; set; } // 👈 نص السؤال

        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }

        [Required]
        public string CorrectAnswer { get; set; } // 👈 الإجابة الصحيحة

        public int QuizID { get; set; }
        public Quiz Quiz { get; set; }
    }
}
