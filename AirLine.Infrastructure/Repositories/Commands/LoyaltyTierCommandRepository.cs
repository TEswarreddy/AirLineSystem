using AirLine.Domain.Entities;
using AirLine.Infrastructure.Database;
using AirLine.Application.Interfaces.Repositories.Commands;
namespace AirLine.Infrastructure.Repositories.Commands
{
    public class LoyaltyTierCommandRepository : ILoyaltyTierCommandRepository
    {
        private readonly AppDbContext _context;

        public LoyaltyTierCommandRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(LoyaltyTier entity)
        {
            _context.LoyaltyTiers.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(LoyaltyTier entity)
        {
            _context.LoyaltyTiers.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(LoyaltyTier entity)
        {
            _context.LoyaltyTiers.Remove(entity);
            return Task.CompletedTask;
        }
    }
}