using System.ComponentModel.DataAnnotations;

public class Admin
{
    [Key]
    public int AdminID { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; }

    public ICollection<Notification> Notifications { get; set; }
}