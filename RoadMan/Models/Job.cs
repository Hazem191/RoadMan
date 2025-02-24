using RoadMan.Models;
using System.ComponentModel.DataAnnotations;

public class Job
{
    [Key]
    public int JobID { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    // Navigation Properties
    public ICollection<UserJob> UserJobs { get; set; } = new List<UserJob>();

    public ICollection<ServiceJob> ServiceJobs { get; set; } = new List<ServiceJob>();
}