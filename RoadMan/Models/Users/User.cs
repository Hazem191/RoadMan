using RoadMan.Models.Ai;
using RoadMan.Models.User_Assignments.Assignments;
using RoadMan.Models.Users;
using System.ComponentModel.DataAnnotations;

public class User
{
    [Key]
    public int UserID { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }

    [StringLength(6)]
    public string? PasswordResetOTP { get; set; }

    public DateTime? PasswordResetOTPExpiry { get; set; }
    public ICollection<UserAssignment> UserAssignments { get; set; } = new List<UserAssignment>(); // 👈 أضف هذا السطر

    public string? GoogleId { get; set; }

    [Required]
    public string Photo { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    // Navigation Properties
    public Progress Progress { get; set; }

    public Recommendation Recommendation { get; set; }
    public ICollection<UserJob> UserJobs { get; set; }
    public ICollection<UserTrack> UserTracks { get; set; }
    public ICollection<Notification> Notifications { get; set; }
}