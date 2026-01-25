using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using P1.Models;
using P1.Models.Dtos;
using P1.Repositories.Interfaces;
using P1.Services.Interfaces;
using P1.Utilities.Exceptions;

namespace P1.Services;

public class LoginService : ILoginService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly IRefreshRepository _refreshRepository;
    private readonly Jwt _jwt;

    public LoginService(UserManager<User> userManager, SignInManager<User> signInManager, ITokenService tokenService, IOptions<Jwt> options,
        IRefreshRepository refreshRepository)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _jwt = options.Value;
        _refreshRepository = refreshRepository;
    }

    public async Task<AuthDto> Login(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new ProjectException("Credenciales inválidas");

        if (!user.IsActive)
        {
            throw new ProjectException("Usuario inactivo");
        }

        var signIn = await _signInManager.CheckPasswordSignInAsync(user,dto.Password,lockoutOnFailure: true);

        if (signIn.IsLockedOut)
        {
            throw new ProjectException("Usuario bloqueado por intentos fallidos");
        }


        if (signIn.IsNotAllowed)
        {
            throw new ProjectException("Usuario no autorizado para iniciar sesión");
        }

        if (!signIn.Succeeded)
        {
            throw new ProjectException("Credenciales inválidas");
        }       

        await _refreshRepository.RemoveRefreshTokenAsync(user.Id);

        var accessToken = await _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        await _refreshRepository.AddRefreshTokenAsync(new RefreshToken
        {
            TokenHash = TokenService.HashToken(refreshToken),
            UserId = user.Id,
            Expires = DateTime.UtcNow.AddDays(_jwt.RefreshTokenDays),
            IsRevoked = false
        });

        return new AuthDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }
}

    