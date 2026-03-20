using Microsoft.EntityFrameworkCore;
using AirLine.Domain.Entities;
using AirLine.Infrastructure.Database;
using AirLine.Application.Interfaces.Repositories.Queries;
namespace AirLine.Infrastructure.Repositories.Queries
{
    public class LoyaltyAccountQueryRepository : ILoyaltyAccountQueryRepository
    {
        private readonly AppDbContext _context;

        public LoyaltyAccountQueryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LoyaltyAccount?> GetByIdAsync(Guid id)
        {
            return await _context.LoyaltyAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<List<LoyaltyAccount>> GetAllAsync()
        {
            return await _context.LoyaltyAccounts
                .OrderByDescending(a => a.LastUpdated)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<LoyaltyAccount?> GetLoyaltyAccountAsync(Guid userId)
        {
            return await _context.LoyaltyAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.UserId == userId);
        }
    }
}