using Microsoft.EntityFrameworkCore;
using PLM.Data;
using PLM.Models;

namespace PLM.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddAsync(User user)
        {
            await _context.Utilisateurs.AddAsync(user);
            await _context.SaveChangesAsync();
        }
    }
}