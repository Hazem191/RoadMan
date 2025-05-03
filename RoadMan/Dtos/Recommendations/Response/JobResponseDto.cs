namespace RoadMan.Dtos.Recommendations.Response
{
    public class JobResponseDto
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Requirements { get; set; }
        public string? Salary { get; set; }
        public string? Url { get; set; }
        public string? Level { get; set; }
        public string? Location { get; set; }
        public string? WorkModel { get; set; }
        public string? JobType { get; set; }
        public string? JobDetails { get; set; }
        public string? JobResponsibilities { get; set; }
        public string? Company { get; set; }
    }
}