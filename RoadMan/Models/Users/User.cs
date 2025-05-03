using RoadMan.Models.NotificationModel;
using RoadMan.Models.Questionnaires;
using RoadMan.Models.RecommendationModel;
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
    public string? EmailVerificationOTP { get; set; }
    public DateTime? EmailVerificationOTPExpiry { get; set; }
    public bool IsEmailVerified { get; set; } = false;


    public string? GoogleId { get; set; }

    public string? Photo { get; set; }

    public DateTime? DateOfBirth { get; set; }

    // Navigation Properties
    public virtual ICollection<UserNotification> UserNotifications { get; set; } = [];

    public virtual ICollection<UserQuestionnaireAnswer> UserAnswers { get; set; } = [];

    public virtual ICollection<UserRecommendation> UserRecommendations { get; set; } = [];
}