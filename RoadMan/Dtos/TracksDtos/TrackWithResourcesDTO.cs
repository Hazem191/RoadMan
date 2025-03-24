namespace RoadMan.Dtos.TracksDtos
{
    public class TrackWithResourcesDTO
    {
        public int TrackId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<TrackResourceDTO> TrackResources { get; set; } = new List<TrackResourceDTO>();
    }
}
