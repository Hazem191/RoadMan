using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoadMan.Models.TracksModel
{
    public class TrackResourceLesson
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Url { get; set; } = string.Empty;

        public int EstimatedDuration { get; set; }

        [ForeignKey("TrackResource")]
        public int TrackResourceId { get; set; }

        public virtual TrackResource TrackResource { get; set; } = null!;
    }

 
}