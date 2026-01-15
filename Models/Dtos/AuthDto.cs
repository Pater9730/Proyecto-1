namespace P1.Models.Dtos
{
    public class AuthDto
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
    }
}
