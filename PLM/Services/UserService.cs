using BCrypt.Net;
using PLM.DTOs;
using PLM.Models;
using PLM.Repositories;

namespace PLM.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<User?> CreateUserAsync(UserCreateDto dto)
        {
            // Vérifie si l'email existe déjà
            var existingUser = await _repository.GetByEmailAsync(dto.Email);
            if (existingUser != null)
                return null;

            var user = new User
            {
                Nom = dto.Nom,
                Email = dto.Email,
                MotDePasse = BCrypt.Net.BCrypt.HashPassword(dto.MotDePasse),
                Role = dto.Role,
                Actif = dto.Actif
            };

            await _repository.AddAsync(user);
            return user;
        }

        public async Task<User?> UpdateUserAsync(int id, UserUpdateDto dto)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return null;

            // Met à jour uniquement les champs non nuls
            if (!string.IsNullOrEmpty(dto.Nom)) user.Nom = dto.Nom;
            if (!string.IsNullOrEmpty(dto.Email)) user.Email = dto.Email;
            if (dto.Role.HasValue) user.Role = dto.Role.Value;
            if (dto.Actif.HasValue) user.Actif = dto.Actif.Value;

            await _repository.UpdateAsync(user);
            return user;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return false;

            await _repository.DeleteAsync(user);
            return true;
        }

        public async Task<bool> UpdateUserRoleAsync(int id, RoleEnum newRole)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return false;

            user.Role = newRole;
            await _repository.UpdateAsync(user);
            return true;
        }
    }
}