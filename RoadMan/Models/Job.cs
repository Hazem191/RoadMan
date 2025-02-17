using RoadMan.Models;
using System.ComponentModel.DataAnnotations;

public class Job
{
    [Key]
    public int JobID { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [StringLength(500)]
    public string Description { get; set; }

    // Navigation Properties
    public ICollection<UserJob> UserJobs { get; set; }
    public ICollection<ServiceJob> ServiceJobs { get; set; }
}