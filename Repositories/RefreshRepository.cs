using Microsoft.EntityFrameworkCore;
using P1.Models;
using P1.Repositories.Interfaces;
using P1.Services;

namespace P1.Repositories
{
    public class RefreshRepository(Appdbcontext context) : IRefreshRepository
    {
        private readonly Appdbcontext _context = context;

        public async Task AddRefreshTokenAsync(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveRefreshTokenAsync(string userId)
        {
            _context.RefreshTokens.RemoveRange(_context.RefreshTokens.Where(x => x.UserId == userId));
            await _context.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash)
        {
            return await _context.RefreshTokens.Include(x=>x.User).FirstOrDefaultAsync(x => x.TokenHash == tokenHash);
        }

    }
}
