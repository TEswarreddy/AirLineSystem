using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces.Repositories.Queries
{
    public interface ILoyaltyAccountQueryRepository : IQueryRepository<LoyaltyAccount>
    {
        Task<LoyaltyAccount?> GetLoyaltyAccountAsync(Guid userId);
    }
}