using System.ComponentModel.DataAnnotations;

public class Recommendation
{
    [Key]
    public int RecommendationID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    [StringLength(2000)]
    public string Content { get; set; }

    // Navigation Property
    public User User { get; set; }
}