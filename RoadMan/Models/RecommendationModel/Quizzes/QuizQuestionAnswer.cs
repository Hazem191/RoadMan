using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.RecommendationModel.Quizzes
{
    public class QuizQuestionAnswer
    {
        [Key]
        public int Id { get; set; }

        public int QuestionId { get; set; }
        public string Text { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }

        public virtual QuizQuestion Question { get; set; } = null!;
    }
}