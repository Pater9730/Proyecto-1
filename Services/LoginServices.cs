using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using P1.Models;
using P1.Models.Dtos;
using P1.Services.Interfaces;
using P1.Utilities.Exceptions;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace P1.Services;

public class LoginServices : ILoginServices
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly Appdbcontext _context;
    private readonly Jwt _jwt;

    public LoginServices( UserManager<User> userManager,SignInManager<User> signInManager,ITokenService tokenService,
        IOptions<Jwt> options,
        Appdbcontext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _context = context;
        _jwt = options.Value;
    }

    public async Task Register(RegisterDto dto)
    {
        if (await _userManager.FindByEmailAsync(dto.Email) != null)
        {
            throw new ProjectException("El usuario ya existe");
        }

        var user = new User
        {
            UserName = dto.Email,
            Email = dto.Email,
            IsActive = true,
            EmailConfirmed = true 
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            throw new ProjectException( string.Join(" | ", result.Errors.Select(e => e.Description)) );
        }
            
    }

    public async Task<AuthDto> Login(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new ProjectException("Credenciales inválidas");

        if (!user.IsActive)
        {
            throw new ProjectException("Usuario inactivo");
        }
            
        var signIn = await _signInManager.CheckPasswordSignInAsync(
            user,
            dto.Password,
            lockoutOnFailure: true
        );

        if (!signIn.Succeeded)
        {
            throw new ProjectException("Credenciales inválidas");
        }
           
        _context.RefreshTokens.RemoveRange(_context.RefreshTokens.Where(x => x.UserId == user.Id));

        var accessToken = await _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        _context.RefreshTokens.Add(new RefreshToken
        {
            TokenHash = TokenService.HashToken(refreshToken),
            UserId = user.Id,
            Expires = DateTime.UtcNow.AddDays(_jwt.RefreshTokenDays),
            IsRevoked = false
        });

        await _context.SaveChangesAsync();

        return new AuthDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }

    public async Task<AuthDto> Refresh(string refreshToken)
    {
        var hash = TokenService.HashToken(refreshToken);

        var stored = await _context.RefreshTokens.Include(x => x.User).FirstOrDefaultAsync(x => x.TokenHash == hash && x.Expires > DateTime.UtcNow && !x.IsRevoked
            );

        if (stored == null)
        {
            throw new ProjectException("Refresh token inválido");
        }
          

        if (!stored.User.IsActive)
        {
            throw new ProjectException("Usuario inactivo");
        }
            

        stored.IsRevoked = true;

        var newAccessToken = await _tokenService.GenerateAccessToken(stored.User);

        var newRefreshToken = _tokenService.GenerateRefreshToken();

        _context.RefreshTokens.Add(new RefreshToken
        {
            TokenHash = TokenService.HashToken(newRefreshToken),
            UserId = stored.UserId,
            Expires = DateTime.UtcNow.AddDays(_jwt.RefreshTokenDays),
            IsRevoked = false
        });

        await _context.SaveChangesAsync();

        return new AuthDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken
        };
    }
}

