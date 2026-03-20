using AirLine.Application.DTOs;
namespace AirLine.Application.Interfaces.Services
{
    public interface IRoleService
    {
        Task CreateRoleAsync(RoleDto dto);
        Task UpdateRoleAsync(RoleDto roleDto);
        Task DeleteRoleAsync(DeleteRoleDto roleDto);
    }
}