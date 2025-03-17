using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.User
{
    public class UserJobDto
    {
        public int UserID { get; set; }
        public int JobID { get; set; }
        public string JobDetails { get; set; }
        public string ApplicationStatus { get; set; }
        public DateTime ApplicationDate { get; set; }
    }
}
