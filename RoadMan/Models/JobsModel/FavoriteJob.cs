using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.JobsModel
{
    public class FavoriteJob
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public int JobId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; } = null!;

        [ForeignKey(nameof(JobId))]
        public virtual JobResource JobResource { get; set; } = null!;
    }
}
