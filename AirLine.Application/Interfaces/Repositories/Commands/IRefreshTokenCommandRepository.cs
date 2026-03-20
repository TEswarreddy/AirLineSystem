using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces.Repositories.Commands
{
    public interface IRefreshTokenCommandRepository : ICommandRepository<RefreshToken>
    {
    }
}