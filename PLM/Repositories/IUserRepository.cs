using PLM.Models;

namespace PLM.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email); // nullable
        Task AddAsync(User user);
    }
}