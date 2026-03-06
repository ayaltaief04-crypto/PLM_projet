using PLM.DTOs;

namespace PLM.Services
{
    public interface IUserService
    {
        Task<string?> RegisterAsync(UserRegisterDto dto); // nullable
        Task<string?> LoginAsync(UserLoginDto dto);      // nullable
    }
}