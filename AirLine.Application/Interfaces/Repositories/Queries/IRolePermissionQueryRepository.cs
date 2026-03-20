using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces.Repositories.Queries
{
    public interface IRolePermissionQueryRepository : IQueryRepository<RolePermission>
    {
        Task<bool> RolePermissionExists(Guid roleId, Guid permissionId);
        Task<List<string>> GetPermissionsByUserIdAsync(Guid userId);
    }
}