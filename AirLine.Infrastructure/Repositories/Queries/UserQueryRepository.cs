using Microsoft.EntityFrameworkCore;
using AirLine.Domain.Entities;
using AirLine.Infrastructure.Database;
using AirLine.Application.Interfaces.Repositories.Queries;
namespace AirLine.Infrastructure.Repositories.Queries
{
    public class UserQueryRepository : IUserQueryRepository
    {
        private readonly AppDbContext _context;

        public UserQueryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserWithProfileAsync(Guid userId)
        {
            return await _context.Users
                .Include(u => u.UserProfile)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId);
        }
    }
}