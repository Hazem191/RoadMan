using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoadMan.Models.Ai
{
    public class Recommendation
    {
        [Key]
        public int RecommendationID { get; set; }

        [Required]
        public int UserID { get; set; }

        [ForeignKey("Track")]
        public int? TrackId { get; set; } // يمكن أن يكون المسار اختياريًا

        [ForeignKey("Job")]
        public int? JobId { get; set; } // يمكن أن يكون الوظيفة اختيارية

        [Required]
        public string AiResponse { get; set; } = string.Empty;
        public string SuggestedTrack { get; set; } = string.Empty;


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ✅ العلاقات مع الجداول الأخرى
        public User User { get; set; } = null!;
        public Track? Track { get; set; }
        public Job? Job { get; set; }
    }
}
