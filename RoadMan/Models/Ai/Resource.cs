using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.Ai
{
    public class Resource
    {
        [Key]
        public int ResourceID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;

        [ForeignKey("Recommendation")]
        public int RecommendationID { get; set; }
        public Recommendation Recommendation { get; set; } = null!;
    }
}
