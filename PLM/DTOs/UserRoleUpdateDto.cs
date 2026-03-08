using PLM.Models;
using System.ComponentModel.DataAnnotations;

namespace PLM.DTOs
{
    public class UserRoleUpdateDto
    {
        [Required]
        public RoleEnum Role { get; set; }
    }
}