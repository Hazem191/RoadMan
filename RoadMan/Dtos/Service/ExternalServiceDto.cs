using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.Service
{
    public class ExternalServiceDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(500)]
        public string APIEndpoint { get; set; }

    }
}
