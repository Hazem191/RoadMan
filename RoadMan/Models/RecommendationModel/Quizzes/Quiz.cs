using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.RecommendationModel.Quizzes
{
    public class Quiz
    {
        [Key]
        public int Id { get; set; }

        public int UserRecommendationId { get; set; }

        public int? UserRecommendationResourceId { get; set; }

        public string Title { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsCompleted { get; set; } = false;


        public virtual UserRecommendation UserRecommendation { get; set; } = null!;

        public virtual UserRecommendationResource? UserRecommendationResource { get; set; }
        public virtual ICollection<QuizQuestion> Questions { get; set; } = [];
    }
}