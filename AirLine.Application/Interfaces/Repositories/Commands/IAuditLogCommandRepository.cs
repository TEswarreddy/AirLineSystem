using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces.Repositories.Commands 
{
    public interface IAuditLogCommandRepository : ICommandRepository<AuditLog>
    {
    }
}