using RoadMan.Models.TracksModel;
using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.NotificationModel
{
    public class NotificationMessage
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public NotificationType Type { get; set; }
        public int? TrackId { get; set; }
        public virtual Track Track { get; set; }
    }

    public enum NotificationType
    {
        Reminder = 1,
        Motivation = 2
    }
}