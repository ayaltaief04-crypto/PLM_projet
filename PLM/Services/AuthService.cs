using BCrypt.Net;
using PLM.DTOs;
using PLM.Models;
using PLM.Repositories;
using PLM.Helpers;

namespace PLM.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repository;
        private readonly JwtHelper _jwtHelper;

        public AuthService(IAuthRepository repository, JwtHelper jwtHelper)
        {
            _repository = repository;
            _jwtHelper = jwtHelper;
        }

        public async Task<string?> RegisterAsync(UserRegisterDto dto)
        {
            var existingUser = await _repository.GetByEmailAsync(dto.Email);
            if (existingUser != null) return null;

            var user = new User
            {
                Nom = dto.Nom,
                Email = dto.Email,
                MotDePasse = BCrypt.Net.BCrypt.HashPassword(dto.MotDePasse),
                Role = dto.Role
            };

            await _repository.AddAsync(user);
            return _jwtHelper.GenerateToken(user);
        }

        public async Task<string?> LoginAsync(UserLoginDto dto)
        {
            var user = await _repository.GetByEmailAsync(dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.MotDePasse, user.MotDePasse)) return null;
            return _jwtHelper.GenerateToken(user);
        }

        // ✅ AJOUT DE LA MÉTHODE MANQUANTE
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _repository.GetByEmailAsync(email);
        }
    }
}