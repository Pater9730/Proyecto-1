using P1.Models;
using P1.Models.Dtos;

namespace P1.Services.Interfaces;

public interface ILoginService
{
    Task<AuthDto> Login(LoginDto dto);
    
}
