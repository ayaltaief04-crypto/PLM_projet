using Microsoft.AspNetCore.Mvc;
using PLM.DTOs;
using PLM.Services;
using System.Text.Json.Serialization;

namespace PLM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _service;

        public AuthController(IUserService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto) // ✅ ajout de [FromBody]
        {
            var token = await _service.RegisterAsync(dto);

            if (token == null)
            {
                return BadRequest(new { message = "Impossible de créer l'utilisateur. Vérifiez les informations." });
            }

            return Ok(new { token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto) // ✅ ajout de [FromBody]
        {
            var token = await _service.LoginAsync(dto);

            if (token == null)
            {
                return Unauthorized(new { message = "Email ou mot de passe incorrect." });
            }

            return Ok(new { token });
        }
    }
}