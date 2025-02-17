using Microsoft.EntityFrameworkCore;
using RoadMan.Models;
using System.ComponentModel.DataAnnotations;

public class User
{
    [Key]
    public int UserID { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; }

    public byte[] PasswordHash { get; set; }
    public byte[] PasswordSalt { get; set; } 

    [Required]
    public string Photo { get; set; }

    public DateTime DateOfBirth { get; set; }
    public string? GoogleId { get; set; } //  لحسابات Google

    // Navigation Properties
    public Progress Progress { get; set; }
    public Recommendation Recommendation { get; set; }
    public ICollection<UserJob> UserJobs { get; set; }
    public ICollection<UserTrack> UserTracks { get; set; }
    public ICollection<Notification> Notifications { get; set; }
}