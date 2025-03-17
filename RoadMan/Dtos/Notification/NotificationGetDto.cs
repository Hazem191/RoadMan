namespace RoadMan.Dtos.Notification
{
    public class NotificationGetDto
    {
        public int NotificationID { get; set; }
        public string Message { get; set; }
        public int UserID { get; set; }
        public DateTime Timestamp { get; set; }
        public int AdminID { get; set; }
    }
}
