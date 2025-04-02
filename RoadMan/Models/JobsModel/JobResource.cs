using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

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

        [ForeignKey("Job")]
        public int JobId { get; set; }
        public virtual Job Job { get; set; } // الربط بين مصدر الوظيفة والوظيفة نفسها
    }
}
