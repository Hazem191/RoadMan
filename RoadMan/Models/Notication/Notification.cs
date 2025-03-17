using System.ComponentModel.DataAnnotations;

public class Notification
{
    [Key]
    public int NotificationID { get; set; }

    [Required]
    [StringLength(1000)]
    public string Message { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    public DateTime Timestamp { get; set; }

    [Required]
    public int AdminID { get; set; }

    // Navigation Properties
    public User User { get; set; }
    public Admin Admin { get; set; }
}