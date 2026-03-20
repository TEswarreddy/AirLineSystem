using AirLine.Domain.Entities;
using AirLine.Application.DTOs;
namespace AirLine.Application.Interfaces.Services
{
    public interface IAuditService
    {
        Task LogAsync(CreateAuditLogDto dto);

        Task<List<AuditLogResponseDto>> GetUserAuditLogsAsync(Guid userId);
        Task<List<AuditLogResponseDto>> GetEntityAuditLogsAsync(string entityName, Guid entityId);
        Task<List<AuditLogResponseDto>> GetAllLogsAsync();
    }
}
