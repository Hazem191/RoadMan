namespace RoadMan.Models.Users
{
    public class UserTrack
    {
        public int UserID { get; set; }
        public int TrackID { get; set; }
        public string? ContentDetails { get; set; }

        // Navigation Properties
        public User User { get; set; }
        public Track Track { get; set; }
    }
}
