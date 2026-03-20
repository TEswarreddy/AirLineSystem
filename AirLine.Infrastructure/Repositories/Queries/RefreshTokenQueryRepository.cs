using Microsoft.EntityFrameworkCore;
using AirLine.Domain.Entities;
using AirLine.Infrastructure.Database;
using AirLine.Application.Interfaces.Repositories.Queries;
namespace AirLine.Infrastructure.Repositories.Queries
{
    public class RefreshTokenQueryRepository : IRefreshTokenQueryRepository
    {
        private readonly AppDbContext _context;

        public RefreshTokenQueryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RefreshToken?> GetByIdAsync(Guid id)
        {
            return await _context.RefreshTokens
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<RefreshToken>> GetAllAsync()
        {
            return await _context.RefreshTokens
                .OrderByDescending(r => r.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
        {
            return await _context.RefreshTokens
                .Include(r => r.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Token == token);
        }
    }
}