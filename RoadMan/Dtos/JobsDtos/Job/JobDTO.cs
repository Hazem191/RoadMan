using RoadMan.Dtos.JobsDtos.JobResource;

namespace RoadMan.Dtos.JobsDtos.Job
{
    public class JobDTO
    {
        public int JobId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int TrackId { get; set; }
        public string TrackName { get; set; } = string.Empty;  // إضافة اسم التراك عند الاسترجاع
        public List<JobResourceDTO> JobResources { get; set; } = new List<JobResourceDTO>();

    }
}
