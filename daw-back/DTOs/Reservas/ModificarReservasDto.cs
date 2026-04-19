using System.ComponentModel.DataAnnotations;
using daw_back.Models.Enums;

namespace daw_back.DTOs.Reservas
{
    public class ModificarReservasDto
    {
        [StringLength(100)]
        public string? NombreCliente { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? EmailCliente { get; set; }

        [StringLength(20)]
        public string? TelefonoCliente { get; set; }

        public DateTime? HorarioReserva { get; set; }

        public TipoReserva? TipoReserva { get; set; }

        public Guid? ZonaId { get; set; }

        [Range(1, int.MaxValue)]
        public int? NumComensales { get; set; }

        [StringLength(500)]
        public string? Notas { get; set; }
    }
}
