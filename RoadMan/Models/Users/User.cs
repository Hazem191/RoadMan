using RoadMan.Models.NotificationModel;
using RoadMan.Models.Questionnaires;
using RoadMan.Models.RecommendationModel;
using RoadMan.Models.TracksModel;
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

    public string? GoogleId { get; set; }

    [Required]
    public string Photo { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    // Navigation Properties

    public virtual ICollection<MotivationMessage> MotivationMessages { get; set; } = [];
    public virtual ICollection<UserQuestionnaireAnswer> UserAnswers { get; set; } = [];

    public virtual ICollection<UserRecommendation> UserRecommendations { get; set; } = [];
}

