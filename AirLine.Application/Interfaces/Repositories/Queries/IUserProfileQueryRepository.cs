using AirLine.Domain.Entities;

namespace AirLine.Application.Interfaces.Repositories.Queries
{
    public interface IUserProfileQueryRepository : IQueryRepository<UserProfile>
    {
        Task<UserProfile?> GetUserProfileAsync(Guid userId);
    }
}