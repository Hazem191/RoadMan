namespace RoadMan.Dtos.User
{
    public class UserInfoDto
    {
        public int UserID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Photo { get; set; } // الرابط الكامل
        public string? PhotoBase64 { get; set; }

        public DateTime? DateOfBirth { get; set; }
    }
}
