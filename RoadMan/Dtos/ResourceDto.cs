namespace RoadMan.Dtos
{
    public class ResourceDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty; // job or track
        public string Link { get; set; } = string.Empty;
    }
}
