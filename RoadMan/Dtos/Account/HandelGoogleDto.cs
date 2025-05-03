namespace RoadMan.Dtos.Account
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public UserAuthInfoDto User { get; set; } = null!;
        public AuthMetadataDto Metadata { get; set; } = null!;
    }

    public class UserAuthInfoDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhotoUrl { get; set; } = null!;
        public AuthMethodsDto AuthMethods { get; set; } = null!;
    }

    public class AuthMethodsDto
    {
        public bool HasPassword { get; set; }
        public bool HasGoogle { get; set; }
    }

    public class AuthMetadataDto
    {
        public bool IsNewUser { get; set; }
        public DateTime? FirstLogin { get; set; }
    }
}
