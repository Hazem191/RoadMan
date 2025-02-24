using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoadMan.Dtos
{
    public class TrackDto
    {
        public int? TrackID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } 

        [StringLength(500)]
        public string Description { get; set; }

    }
}
