using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoadMan.Models.JobsModel
{
    public class JobResource
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int JobResourceId { get; set; }

        [Required, MaxLength(50)]
        public string Level { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Language { get; set; } = string.Empty;

        [Required]
        public string Url { get; set; } = string.Empty;

        public string Salary { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string WorkModel { get; set; } = string.Empty;//(Remotly , etc)
        public string JobResponsibilities { get; set; } = string.Empty;
        public string JobDetails { get; set; } = string.Empty;
        public string JobType { get; set; } = string.Empty; //(part-time , full-time,etc)

        [ForeignKey("Job")]
        public int JobId { get; set; }

        public virtual Job Job { get; set; } // الربط بين مصدر الوظيفة والوظيفة نفسها
    }
}