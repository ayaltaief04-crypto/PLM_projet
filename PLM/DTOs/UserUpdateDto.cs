using PLM.Models;

namespace PLM.DTOs
{
    public class UserUpdateDto
    {
        public string? Nom { get; set; }
        public string? Email { get; set; }
        public RoleEnum? Role { get; set; }
        public bool? Actif { get; set; }
    }
}
