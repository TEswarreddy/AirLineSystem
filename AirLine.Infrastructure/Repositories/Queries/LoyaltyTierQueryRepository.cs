using Microsoft.EntityFrameworkCore;
using AirLine.Domain.Entities;
using AirLine.Infrastructure.Database;
using AirLine.Application.Interfaces.Repositories.Queries;
namespace AirLine.Infrastructure.Repositories.Queries
{
    public class LoyaltyTierQueryRepository : ILoyaltyTierQueryRepository
    {
        private readonly AppDbContext _context;

        public LoyaltyTierQueryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LoyaltyTier?> GetByIdAsync(Guid id)
        {
            return await _context.LoyaltyTiers
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<List<LoyaltyTier>> GetAllAsync()
        {
            return await _context.LoyaltyTiers
                .OrderByDescending(t => t.Name)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<LoyaltyTier?> GetByNameAsync(string name)
        {
            return await _context.LoyaltyTiers
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Name == name);
        }
    }
}