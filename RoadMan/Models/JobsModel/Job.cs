using RoadMan.Models.TracksModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoadMan.Models.JobsModel
{
    public class Job
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int JobId { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string Requirements { get; set; } = string.Empty;

        public virtual List<JobResource> JobResources { get; set; } = new List<JobResource>();

        [ForeignKey("Track")]
        public int TrackId { get; set; }

        public virtual Track Track { get; set; } // الربط بين الوظيفة والتراك
    }
}