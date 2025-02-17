using RoadMan.Models;
using System.ComponentModel.DataAnnotations;

public class ExternalService
{
    [Key]
    public int ServiceID { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    [StringLength(500)]
    public string APIEndpoint { get; set; }

    // Navigation Properties
    public ICollection<ServiceTrack> ServiceTracks { get; set; }
    public ICollection<ServiceJob> ServiceJobs { get; set; }
}