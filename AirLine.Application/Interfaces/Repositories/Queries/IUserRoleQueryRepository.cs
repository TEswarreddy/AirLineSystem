using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces.Repositories.Queries
{
    public interface IUserRoleQueryRepository : IQueryRepository<UserRole>
    {
        Task<List<string>> GetUserRolesAsync(Guid userId);
        Task<bool> UserRoleExists(Guid userId, Guid roleId);
    }
}