namespace RoadMan.Dtos.NotificationDtos
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public DateTime CreationDate { get; set; }
        public bool Read { get; set; }
    }
}