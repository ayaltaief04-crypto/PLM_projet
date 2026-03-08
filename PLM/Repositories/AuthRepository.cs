using Microsoft.EntityFrameworkCore;
using PLM.Data;
using PLM.Models;

namespace PLM.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        // Récupère un utilisateur par email
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        // Ajoute un nouvel utilisateur
        public async Task AddAsync(User user)
        {
            await _context.Utilisateurs.AddAsync(user);
            await _context.SaveChangesAsync();
        }
    }
}