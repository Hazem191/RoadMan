using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos
{
    public class RecommendationDto
    {
        public int UserID { get; set; }

        [Required]
        [StringLength(2000)]
        public string Content { get; set; }
    }
}
