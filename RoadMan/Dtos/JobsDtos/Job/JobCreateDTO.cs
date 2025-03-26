namespace RoadMan.Dtos.JobsDtos.Job
{
    public class JobCreateDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int TrackId { get; set; }  // الوظيفة مرتبطة بتراك معين
    }
}
