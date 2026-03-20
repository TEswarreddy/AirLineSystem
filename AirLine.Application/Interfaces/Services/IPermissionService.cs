using AirLine.Application.DTOs;
namespace AirLine.Application.Interfaces.Services
{
    public interface IPermissionService
    {
        Task CreatePermissionAsync(CreatePermissionDto dto);
    }
}