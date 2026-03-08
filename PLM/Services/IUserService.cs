using PLM.DTOs;
using PLM.Models;

public interface IUserService
{
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<User?> GetUserByIdAsync(int id);
    Task<User?> CreateUserAsync(UserCreateDto dto);
    Task<User?> UpdateUserAsync(int id, UserUpdateDto dto);
    Task<bool> DeleteUserAsync(int id);
    Task<bool> UpdateUserRoleAsync(int id, RoleEnum newRole);
}
