using System.ComponentModel.DataAnnotations;

namespace RoadMan.Dtos.User
{
    public class UserInputDto
    {
        [Required]
        public int UserID { get; set; }

        [Required]
        public string Answers { get; set; } = string.Empty;
    }
}
