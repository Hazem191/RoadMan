using System.ComponentModel.DataAnnotations;

public class Progress
{
    [Key]
    public int ProgressID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    public bool CompletionStatus { get; set; }

    [Range(0, 100)]
    public int ProgressPercentage { get; set; }

    // Navigation Property
    public User User { get; set; }
}