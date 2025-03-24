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

        [Required, MaxLength(50)]
        public string Language { get; set; } = string.Empty;
        [Required]
        public string Link { get; set; } = string.Empty;

        [ForeignKey("Track")]
        public int TrackId { get; set; }
        public Track Track { get; set; } 
    }
}
