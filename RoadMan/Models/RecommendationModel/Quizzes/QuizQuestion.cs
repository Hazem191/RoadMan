using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.RecommendationModel.Quizzes
{
    public class QuizQuestion
    {
        [Key]
        public int Id { get; set; }

        public int QuizId { get; set; }
        public string Text { get; set; } = string.Empty;

        public virtual Quiz Quiz { get; set; } = null!;
        public virtual ICollection<QuizQuestionAnswer> Answers { get; set; } = [];
    }
}