using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces.Repositories.Commands
{
    public interface IUserRoleCommandRepository : ICommandRepository<UserRole>
    {
        Task AssignRoleAsync(Guid userId, Guid roleId);
    }
}