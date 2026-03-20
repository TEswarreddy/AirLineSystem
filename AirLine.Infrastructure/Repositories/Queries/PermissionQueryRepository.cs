using Microsoft.EntityFrameworkCore;
using AirLine.Domain.Entities;
using AirLine.Infrastructure.Database;
using AirLine.Application.Interfaces.Repositories.Queries;
namespace AirLine.Infrastructure.Repositories.Queries
{
    public class PermissionQueryRepository : IPermissionQueryRepository
    {
        private readonly AppDbContext _context;

        public PermissionQueryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Permission?> GetByIdAsync(Guid id)
        {
            return await _context.Permissions
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Permission>> GetAllAsync()
        {
            return await _context.Permissions
                .OrderByDescending(p => p.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Permission?> GetByNameAsync(string name)
        {
            return await _context.Permissions
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Name == name);
        }
    }
}