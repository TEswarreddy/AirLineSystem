using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces.Repositories.Queries
{
    public interface ILoyaltyTierQueryRepository : IQueryRepository<LoyaltyTier>
    {
        Task<LoyaltyTier?> GetByNameAsync(string name);
    }
}