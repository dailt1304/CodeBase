using Microsoft.EntityFrameworkCore;
using Vivu.Domain.Entities;
using Vivu.Domain.Interfaces;
using Vivu.Infrastructure.Data;

namespace Vivu.Infrastructure.Repository
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(VivuDbContext context) : base(context)
        {
        }

        public override async Task<User?> GetByIdAsync(Guid id)
        {
            return await _dbSet.AsNoTracking()
                .Include(u => u.UserProfile)
                .Include(u => u.UserSettings)
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public override async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _dbSet.AsNoTracking()
                .Include(u => u.UserProfile)
                .Include(u => u.UserSettings)
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .ToListAsync();
        }

        public async Task<User?> FindByEmailAsync(string email)
        {
            return await _dbSet.AsNoTracking()
                .Include(u => u.UserProfile)
                .Include(u => u.UserSettings)
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant());
        }
    }
}