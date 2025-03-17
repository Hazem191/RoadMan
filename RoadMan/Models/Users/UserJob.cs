using System.ComponentModel.DataAnnotations;

public class UserJob
{
    public int UserID { get; set; }
    public int JobID { get; set; }
    public string JobDetails { get; set; }


    [StringLength(50)]
    public string ApplicationStatus { get; set; }

    public DateTime ApplicationDate { get; set; }

    // Navigation Properties
    public User User { get; set; }
    public Job Job { get; set; }
}