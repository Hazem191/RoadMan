using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.Notification
{
    public class NotificationPostDto
    {
        public string Message { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        public DateTime Timestamp { get; set; }

        [Required]
        public int AdminID { get; set; }
    }
}
