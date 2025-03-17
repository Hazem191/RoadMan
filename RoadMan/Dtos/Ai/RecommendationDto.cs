using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.Ai
{
    public class RecommendationDto
    {
        public int UserID { get; set; }

        [Required]
        [StringLength(2000)]
        public string Content { get; set; }
        public string SuggestedTrack { get; set; } // إضافة المسار المقترح من الذكاء الاصطناعي

    }
}
