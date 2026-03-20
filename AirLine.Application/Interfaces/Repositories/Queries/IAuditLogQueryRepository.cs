using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces.Repositories.Queries
{

    public interface IAuditLogQueryRepository : IQueryRepository<AuditLog>
    {
        Task<List<AuditLog>> GetUserLogsAsync(Guid userId);
        Task<List<AuditLog>> GetEntityLogsAsync(string entityName, Guid entityId);
    }
}