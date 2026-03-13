using Microsoft.AspNetCore.Mvc;
using PLM.DTOs;
using PLM.Services;

namespace PLM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            var token = await _service.LoginAsync(dto);
            if (token == null) return Unauthorized(new { message = "Email ou mot de passe incorrect." });

            var user = await _service.GetUserByEmailAsync(dto.Email);
            if (user == null) return Unauthorized(new { message = "Utilisateur non trouvé." });

            return Ok(new { 
                token = token, 
                role = (int)user.Role,      // Le 5 pour l'admin
                userId = user.IdUtilisateur 
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            var token = await _service.RegisterAsync(dto);
            if (token == null) return BadRequest(new { message = "Erreur inscription" });
            return Ok(new { token });
        }
    }
}