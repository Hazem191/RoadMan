using System.ComponentModel.DataAnnotations;

public class ServiceTrack
{
    public int ServiceID { get; set; }
    public int TrackID { get; set; }

    [StringLength(500)]
    public string ContentDetails { get; set; }

    public DateTime DateAdded { get; set; }

    // Navigation Properties
    public ExternalService ExternalService { get; set; }
    public Track Track { get; set; }
}