using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces.Repositories.Queries
{
    public interface IRefreshTokenQueryRepository : IQueryRepository<RefreshToken>
    {
        Task<RefreshToken?> GetRefreshTokenAsync(string token);
    }
}