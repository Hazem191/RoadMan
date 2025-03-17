using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.Tracks
{
    public class TrackResource
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TrackID { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string VideoUrl { get; set; } = string.Empty;

        [ForeignKey("TrackID")]
        public Track Track { get; set; }
    }
}
