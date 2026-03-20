using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces.Services
{
    public interface IRedemptionService
    {
        void Redeem(LoyaltyAccount account, int points);
        void Reverse(LoyaltyAccount account, int deductedPoints, decimal ticketPrice);
    }
}