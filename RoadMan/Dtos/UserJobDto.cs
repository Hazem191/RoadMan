using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos
{
    public class UserJobDto
    {
        [StringLength(50)]
        public string ApplicationStatus { get; set; }

        public DateTime ApplicationDate { get; set; }
    }
}
