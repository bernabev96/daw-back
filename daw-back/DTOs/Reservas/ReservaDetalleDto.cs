using daw_back.Models.Enums;

namespace daw_back.DTOs.Reservas
{
    public class ReservaDetalleDto
    {
        public Guid Id { get; set; }
        public string CodigoReserva { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
        public string EmailCliente { get; set; } = string.Empty;
        public string TelefonoCliente { get; set; } = string.Empty;
        public DateTime HorarioReserva { get; set; }
        public TipoReserva TipoReserva { get; set; }
        public Guid ZonaId { get; set; }
        public string ZonaNombre { get; set; } = string.Empty;
        public int NumComensales { get; set; }
        public EstadoReserva Estado { get; set; }
        public string? Notas { get; set; }
    }
}
