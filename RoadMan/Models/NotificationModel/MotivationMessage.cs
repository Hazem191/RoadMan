using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.NotificationModel
{
    public class MotivationMessage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        // إضافة ارتباط إلى المستخدم
        public int UserId { get; set; }
        public virtual User User { get; set; }  // ارتباط بالـ User
    }
}
