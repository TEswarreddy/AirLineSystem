using AirLine.Domain.Entities;
using AirLine.Infrastructure.Database;
using AirLine.Application.Interfaces.Repositories.Commands;
namespace AirLine.Infrastructure.Repositories.Commands
{
    public class RolePermissionCommandRepository : IRolePermissionCommandRepository
    {
        private readonly AppDbContext _context;

        public RolePermissionCommandRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(RolePermission entity)
        {
            _context.RolePermissions.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(RolePermission entity)
        {
            _context.RolePermissions.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(RolePermission entity)
        {
            _context.RolePermissions.Remove(entity);
            return Task.CompletedTask;
        }
    }
}