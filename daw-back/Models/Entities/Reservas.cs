using System.ComponentModel.DataAnnotations;
using daw_back.Models.Enums;

namespace daw_back.Models.Entities
{
    public class Reserva
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(10)]
        public string CodigoReserva { get; set; } = string.Empty;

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

        public Guid ZonaId { get; set; }
        public Zona Zona { get; set; } = null!;

        [Required]
        [Range(1, int.MaxValue)]
        public int NumComensales { get; set; }

        [Required]
        public EstadoReserva Estado { get; set; } = EstadoReserva.Pendiente;

        [StringLength(500)]
        public string? Notas { get; set; }

        public DateTime CreadoEl { get; set; } = DateTime.UtcNow;
        public DateTime ModificadoEl { get; set; } = DateTime.UtcNow;
        public DateTime? CanceladoEl { get; set; }
    }
}
