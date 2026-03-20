using AirLine.Application.DTOs;
namespace AirLine.Application.Interfaces.Services
{
    public interface IUserRoleService
    {
        Task AssignRoleToUserAsync(AssignRoleDto dto);
    }
}