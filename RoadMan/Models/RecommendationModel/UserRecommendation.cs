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

        public User User { get; set; } = null!;
        public Track Track { get; set; } = null!;
        public ICollection<UserRecommendationResources> userRecommendationResources { get; set; } = [];
    }
}
