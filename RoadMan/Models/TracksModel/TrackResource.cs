using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoadMan.Models.TracksModel
{
    public class TrackResource
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TrackResourceId { get; set; }

        [Required, MaxLength(50)]
        public string Level { get; set; } = string.Empty;
        public string Tilte { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Language { get; set; } = string.Empty;

        [Required]
        public string Url { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string TypeOfContent { get; set; } = string.Empty;

        public int EstimatedDuration { get; set; }

        [ForeignKey("Track")]
        public int TrackId { get; set; }

        public virtual Track Track { get; set; } = null!;

        public virtual ICollection<TrackResourceLesson> Lessons { get; set; } = [];
    }
}