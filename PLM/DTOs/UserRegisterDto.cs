using PLM.Models;
using System.Text.Json.Serialization;

namespace PLM.DTOs
{
    public class UserRegisterDto
    {
        public required string Nom { get; set; }
        public required string Email { get; set; }
        public required string MotDePasse { get; set; }

        // ✅ Cette ligne permet à ASP.NET Core de convertir la chaîne JSON "Admin" en RoleEnum
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public required RoleEnum Role { get; set; }
    }
}