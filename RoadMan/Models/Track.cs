using RoadMan.Models;
using System.ComponentModel.DataAnnotations;

public class Track
{
    [Key]
    public int TrackID { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [StringLength(500)]
    public string Description { get; set; }

    // Navigation Properties
    public ICollection<ServiceTrack> ServiceTracks { get; set; }
    public ICollection<UserTrack> UserTracks { get; set; }
}