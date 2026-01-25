using P1.Models;

namespace P1.Repositories.Interfaces
{
    public interface IRefreshRepository
    {
        Task AddRefreshTokenAsync(RefreshToken refreshToken);
        Task RemoveRefreshTokenAsync(string userId);
        Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash);
    }
}
