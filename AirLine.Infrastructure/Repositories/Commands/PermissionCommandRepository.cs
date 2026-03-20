using AirLine.Domain.Entities;
using AirLine.Infrastructure.Database;
using AirLine.Application.Interfaces.Repositories.Commands;
namespace AirLine.Infrastructure.Repositories.Commands
{
    public class PermissionCommandRepository : IPermissionCommandRepository
    {
        private readonly AppDbContext _context;

        public PermissionCommandRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(Permission entity)
        {
            _context.Permissions.Add(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Permission entity)
        {
            _context.Permissions.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Permission entity)
        {
            _context.Permissions.Remove(entity);
            return Task.CompletedTask;
        }
    }
}