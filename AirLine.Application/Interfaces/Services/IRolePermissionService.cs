using AirLine.Application.DTOs;
namespace AirLine.Application.Interfaces.Services
{
    public interface IRolePermissionService
    {
        Task AssignPermissionToRoleAsync(AssignPermissionDto dto);
    }
}