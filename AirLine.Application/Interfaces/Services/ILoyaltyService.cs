using AirLine.Domain.Entities;

namespace AirLine.Application.Interfaces.Services
{
    public interface ILoyaltyService
    {
        Task AddFlightPointsAsync(Guid userId, decimal ticketPrice);
    }
}