using PLM.DTOs;
using PLM.Models;

namespace PLM.Services
{
    public interface IAuthService
    {
        Task<string?> RegisterAsync(UserRegisterDto dto);
        Task<string?> LoginAsync(UserLoginDto dto);
        Task<User?> GetUserByEmailAsync(string email); // ✅ Déclaré
    }
}