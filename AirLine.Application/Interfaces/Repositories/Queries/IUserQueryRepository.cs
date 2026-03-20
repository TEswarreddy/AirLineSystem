using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces.Repositories.Queries
{
    public interface IUserQueryRepository : IQueryRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetUserWithProfileAsync(Guid userId);
    }
}