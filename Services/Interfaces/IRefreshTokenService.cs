using P1.Models.Dtos;

namespace P1.Services.Interfaces
{
    public interface IRefreshTokenService
    {
        Task<AuthDto> Refresh(string refreshToken);
    }
}
