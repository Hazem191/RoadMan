using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoadMan.Models.TracksModel
{
    public class UserLessonProgress
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public int LessonId { get; set; }

        public bool IsCompleted { get; set; } = false;

        [ForeignKey("LessonId")]
        public virtual TrackResourceLesson Lesson { get; set; } = null!;
    }
}
