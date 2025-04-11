using RoadMan.Models.JobsModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoadMan.Models.RecommendationModel
{
    public class UserRecommendationJob
    {
        [Key]
        public int Id { get; set; }

        public int UserRecommendationId { get; set; }

        [ForeignKey(nameof(JobResource))]
        public int JobId { get; set; }

        public virtual JobResource JobResource { get; set; } = null!;
    }
}