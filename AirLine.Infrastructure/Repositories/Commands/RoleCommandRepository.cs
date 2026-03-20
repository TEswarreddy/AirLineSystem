using AirLine.Domain.Entities;
using AirLine.Infrastructure.Database;
using AirLine.Application.Interfaces.Repositories.Commands;
namespace AirLine.Infrastructure.Repositories.Commands
{
    public class RoleCommandRepository : IRoleCommandRepository
    {
        private readonly AppDbContext _context;

        public RoleCommandRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(Role role)
        {
            _context.Roles.Add(role);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Role role)
        {
            _context.Roles.Update(role);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Role role)
        {
            _context.Roles.Remove(role);
            return Task.CompletedTask;
        }
    }
}