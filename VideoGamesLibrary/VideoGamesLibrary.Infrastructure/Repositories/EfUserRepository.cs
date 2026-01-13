using Microsoft.EntityFrameworkCore;
using VideoGamesLibrary.Domain.Entities;
using VideoGamesLibrary.Domain.Repositories;
using VideoGamesLibrary.Infrastructure.Data;

namespace VideoGamesLibrary.Infrastructure.Repositories
{
    public class EfUserRepository : IUserRepository
    {
        private readonly VideoGameLibraryDbContext _context;

        public EfUserRepository(VideoGameLibraryDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username);
        }
        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);
        }
        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users
                .AsNoTracking()
                .OrderBy(g => g.Id)
                .ToListAsync();
        }

        public async Task<User> AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<bool> UpdateAsync(User user)
        {
            var exists = await _context.Users.AnyAsync(g => g.Id == user.Id);
            if (!exists)
            {
                return false;
            }

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Users.FirstOrDefaultAsync(g => g.Id == id);
            if (entity == null)
            {
                return false;
            }

            _context.Users.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
