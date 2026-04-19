using System.ComponentModel.DataAnnotations;
using daw_back.Models.Enums;

namespace daw_back.Models.Entities
{
    public class UsuarioAdmin
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public AdminUsuarioRol Rol { get; set; } = AdminUsuarioRol.Admin;

        public bool EstaActivo { get; set; } = true;
        public DateTime CreadoEl { get; set; } = DateTime.UtcNow;
        public DateTime ModificadoEl { get; set; } = DateTime.UtcNow;
    }
}
