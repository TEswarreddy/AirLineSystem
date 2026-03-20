using AirLine.Domain.Entities;

namespace AirLine.Application.Interfaces.Services
{
    public interface ILoyaltyAccountService
    {
        Task<LoyaltyAccount> GetOrCreateAsync(Guid userId);

    }
}