using P1.Models.Dtos;

namespace P1.Services.Interfaces
{
    public interface IRegisterService
    {
        Task Register(RegisterDto dto);
    }
}
