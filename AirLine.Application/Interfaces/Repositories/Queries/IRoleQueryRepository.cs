using AirLine.Domain.Entities;

namespace AirLine.Application.Interfaces.Repositories.Queries
{
    public interface IRoleQueryRepository : IQueryRepository<Role>
    {
        Task<Role?> GetRoleByNameAsync(string roleName);
    }
}