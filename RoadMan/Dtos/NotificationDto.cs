using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos
{
    public class NotificationDto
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
