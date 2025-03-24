namespace RoadMan.Dtos.TracksDtos
{
    public class TrackResourceDTO
    {
        public int TrackResourceId { get; set; }
        public string Level { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public int TrackId { get; set; }
    }
}
