using P1.Models;
using P1.Models.Dtos;

namespace P1.Services.Interfaces;

public interface ILoginServices
{
    Task Register(RegisterDto dto);
    Task<AuthDto> Login(LoginDto dto);
    Task<AuthDto> Refresh(string refreshToken);
}
