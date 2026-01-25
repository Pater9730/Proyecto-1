using Microsoft.AspNetCore.Identity;
using P1.Models;
using P1.Models.Dtos;
using P1.Services.Interfaces;
using P1.Utilities.Exceptions;

namespace P1.Services
{
    public class RegisterService : IRegisterService
    {
        private readonly UserManager<User> _userManager;

        public RegisterService(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task Register(RegisterDto dto)
        {
            var user = new User
            {
                UserName = dto.Email,
                Email = dto.Email,
                IsActive = true,
                EmailConfirmed = false 
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                throw new ProjectException(MapErrors(result));
            }

            await _userManager.SetLockoutEnabledAsync(user, true);
        }

        private static string MapErrors(IdentityResult result)
        {
            if (result.Errors.Any(e => e.Code == "DuplicateEmail"))
            {
                return "El correo ya está registrado";
            }
               
            if (result.Errors.Any(e => e.Code.Contains("Password")))
            {
                return "La contraseña no cumple las políticas de seguridad";
            }
               
            return "No fue posible registrar el usuario";
        }
    }
}