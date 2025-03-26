namespace RoadMan.Dtos.JobsDtos.JobResource
{
    public class JobResourceCreateDTO
    {
        public string Level { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public int JobId { get; set; }
    }
}
