namespace RoadMan.Models.NotificationModel
{
    public class UserNotification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int NotificationMessageId { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
        public bool Read { get; set; }
        public virtual User User { get; set; } = null!;
        public virtual NotificationMessage NotificationMessage { get; set; } = null!;
    }
}