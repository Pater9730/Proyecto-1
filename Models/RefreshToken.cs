using Microsoft.AspNetCore.Identity;

namespace P1.Models
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string TokenHash { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public User User { get; set; } = null!;
        public DateTime Expires { get; set; }
        public bool IsRevoked { get; set; }
    }
}
