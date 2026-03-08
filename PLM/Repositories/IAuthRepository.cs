using PLM.Models;

namespace PLM.Repositories
{
    public interface IAuthRepository
    {
        Task<User?> GetByEmailAsync(string email); // nullable
        Task AddAsync(User user);
    }
}