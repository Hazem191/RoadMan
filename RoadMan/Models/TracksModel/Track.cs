using RoadMan.Models.JobsModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RoadMan.Models.TracksModel
{
    public class Track
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TrackId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        // One-to-Many  Track و TrackResource
        public virtual List<TrackResource> TrackResources { get; set; } = new List<TrackResource>();

        // Many-to-One Job و Track
        public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
    }
}