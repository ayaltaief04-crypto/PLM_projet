using PLM.Models;
using System.ComponentModel.DataAnnotations;

namespace PLM.DTOs
{
    public class UserCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string MotDePasse { get; set; } = string.Empty;

        [Required]
        public RoleEnum Role { get; set; }

        public bool Actif { get; set; } = true;
    }
}