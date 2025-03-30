using RoadMan.Models.TracksModel;
using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.RecommendationModel
{
    public class UserRecommendationResources
    {
        [Key]
        public int Id { get; set; }

        public int UserRecommendationId { get; set; }

        public int ResourceId { get; set; }

        [Range(0, 100)]
        public int? ProgressStatus { get; set; }

        public UserRecommendation UserRecommendation { get; set; } = null!;
        public TrackResource TrackResource { get; set; } = null!;
    }
}
