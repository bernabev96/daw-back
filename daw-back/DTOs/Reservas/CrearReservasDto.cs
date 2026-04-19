using System.ComponentModel.DataAnnotations;
using daw_back.Models.Enums;

namespace daw_back.DTOs.Reservas
{
    public class CrearReservasDto
    {
        [Required]
        [StringLength(100)]
        public string NombreCliente { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string EmailCliente { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string TelefonoCliente { get; set; } = string.Empty;

        [Required]
        public DateTime HorarioReserva { get; set; }

        [Required]
        public TipoReserva TipoReserva { get; set; }

        [Required]
        public Guid ZonaId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int NumComensales { get; set; }

        [StringLength(500)]
        public string? Notas { get; set; }
    }
}
