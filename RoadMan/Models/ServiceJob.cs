using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models
{
    public class ServiceJob
    {
        [Key]
        public int ServiceID { get; set; }
        public int JobID { get; set; }
        public string ContentDetails { get; set; }
        public DateTime ApplicationDate { get; set; }

        // Navigation Properties
        public ExternalService ExternalService { get; set; }
        public Job Job { get; set; }
    }
}
