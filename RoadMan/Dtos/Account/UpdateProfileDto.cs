namespace RoadMan.Dtos.Account
{
    public class UpdateProfileDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Photo { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
