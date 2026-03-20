using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces.Repositories.Queries
{
    public interface IPermissionQueryRepository : IQueryRepository<Permission>
    {
        Task<Permission?> GetByNameAsync(string name);
    }
}