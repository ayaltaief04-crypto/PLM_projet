using Microsoft.AspNetCore.Mvc;
using PLM.DTOs;
using PLM.Models;
using PLM.Services;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PLM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        public UsersController(IUserService service) => _service = service;

        // ✅ Vérifie que le JWT contient le rôle Admin
        private bool IsAdmin() =>
            User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value == RoleEnum.Admin.ToString();

        // GET /api/Users
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if (!IsAdmin()) return Forbid();

            var users = await _service.GetAllUsersAsync();
            return Ok(users);
        }

        // POST /api/Users
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserCreateDto dto)
        {
            if (!IsAdmin()) return Forbid();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = await _service.CreateUserAsync(dto);
            if (user == null)
                return BadRequest(new { message = "Email déjà utilisé" });

            return Ok(user);
        }

        // PUT /api/Users/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserUpdateDto dto)
        {
            if (!IsAdmin()) return Forbid();

            var user = await _service.UpdateUserAsync(id, dto);
            if (user == null) return NotFound();

            return Ok(user);
        }

        // DELETE /api/Users/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return Forbid();

            var result = await _service.DeleteUserAsync(id);
            return result ? Ok() : NotFound();
        }

        // PATCH /api/Users/{id}/role
        [HttpPatch("{id}/role")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] UserRoleUpdateDto dto)
        {
            if (!IsAdmin()) return Forbid();

            var result = await _service.UpdateUserRoleAsync(id, dto.Role);
            return result ? Ok() : NotFound();
        }
    }
}