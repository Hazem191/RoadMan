using RoadMan.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Track
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int TrackID { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    // Navigation Properties
    public ICollection<ServiceTrack> ServiceTracks { get; set; } = new List<ServiceTrack>();

    public ICollection<UserTrack> UserTracks { get; set; } = new List<UserTrack>();
}