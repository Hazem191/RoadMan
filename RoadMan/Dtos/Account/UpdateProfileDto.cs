namespace RoadMan.Dtos.Account
{
    public class UpdateProfileDto
    {
        public string Name { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
    }
}