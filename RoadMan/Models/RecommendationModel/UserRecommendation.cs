using RoadMan.Models.RecommendationModel.Quizzes;
using RoadMan.Models.TracksModel;
using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.RecommendationModel
{
    public class UserRecommendation
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public string Level { get; set; } = string.Empty;

        public int TrackId { get; set; }

        public virtual User User { get; set; } = null!;
        public virtual Track Track { get; set; } = null!;

        public bool IsSkill { get; set; }

        public virtual ICollection<UserRecommendationResource> UserRecommendationResources { get; set; } = [];
        public virtual ICollection<UserRecommendationJob> UserRecommendationJobs { get; set; } = [];
        public virtual ICollection<Quiz> Quizzes { get; set; } = [];
    }
}