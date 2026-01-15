using Microsoft.AspNetCore.Identity;
using P1.Models;

namespace P1.Services.Interfaces
{
    public interface ITokenService
    {
        Task <string> GenerateAccessToken(User user);
        string GenerateRefreshToken();
    }
}
