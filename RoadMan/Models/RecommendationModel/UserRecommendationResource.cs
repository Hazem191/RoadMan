using RoadMan.Models.RecommendationModel.Quizzes;
using RoadMan.Models.TracksModel;
using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.RecommendationModel
{
    public class UserRecommendationResource
    {
        [Key]
        public int Id { get; set; }

        public int UserRecommendationId { get; set; }

        public int ResourceId { get; set; }

        [Range(0, 100)]
        public int? ProgressStatus { get; set; }

        public virtual UserRecommendation UserRecommendation { get; set; } = null!;
        public virtual TrackResource TrackResource { get; set; } = null!;

        public virtual ICollection<Quiz> Quizzes { get; set; } = [];
    }
}