using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using P1.Models;
using P1.Models.Dtos;
using P1.Repositories.Interfaces;
using P1.Services.Interfaces;
using P1.Utilities.Exceptions;

namespace P1.Services
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IRefreshRepository _refreshRepository;
        private readonly ITokenService _tokenService;
        private readonly UserManager<User> _userManager;
        private readonly Jwt _jwt;

        public RefreshTokenService(IRefreshRepository refreshRepository, Appdbcontext context, ITokenService tokenService, UserManager<User> userManager,
            IOptions<Jwt> options)
        {
            _refreshRepository = refreshRepository;
            _tokenService = tokenService;
            _userManager = userManager;
            _jwt = options.Value;
        }

        public async Task<AuthDto> Refresh(string refreshToken)
        {
            var tokenHash = TokenService.HashToken(refreshToken);

            var storedToken = await _refreshRepository.GetRefreshTokenByHashAsync(tokenHash);

            if (storedToken == null)
            {
                throw new ProjectException("Refresh token inválido");
            }

            if (storedToken.IsRevoked)
            {
                throw new ProjectException("Sesión comprometida, vuelva a iniciar sesión");
            }

            if (storedToken.Expires <= DateTime.UtcNow)
            {
                throw new ProjectException("Refresh token expirado");
            }

            if (!storedToken.User.IsActive)
            {
                throw new ProjectException("Usuario inactivo");
            }

            if (await _userManager.IsLockedOutAsync(storedToken.User))
            {
                throw new ProjectException("Usuario bloqueado");
            }

            storedToken.IsRevoked = true;
            var newAccessToken = await _tokenService.GenerateAccessToken(storedToken.User);
            var newRefreshToken = _tokenService.GenerateRefreshToken();

            await _refreshRepository.AddRefreshTokenAsync(new RefreshToken
            {
                TokenHash = TokenService.HashToken(refreshToken),
                UserId = storedToken.UserId,
                Expires = DateTime.UtcNow.AddDays(_jwt.RefreshTokenDays),
                IsRevoked = false
            });

            return new AuthDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }
    }
}

