using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PLM.Models
{
    public enum RoleEnum
    {
        Styliste,
        ResponsableMarketing,
        Ingenieurtextile,
        ResponsableAchat,
        ResponsableQualite,
        Admin
    }

    [Table("Utilisateur")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdUtilisateur { get; set; }

        [Required, MaxLength(100)]
        public required string Nom { get; set; }

        [Required, MaxLength(150)]
        public required string Email { get; set; }

        [Required, MaxLength(255)]
        public required string MotDePasse { get; set; }

        [Required]
        public RoleEnum Role { get; set; }

        public bool Actif { get; set; } = true;

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    }
}
