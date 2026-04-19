using daw_back.Models.Enums;

namespace daw_back.DTOs.Reservas
{
    public class ReservasDto
    {
        public Guid Id { get; set; }
        public string CodigoReserva { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
        public DateTime HorarioReserva { get; set; }
        public TipoReserva TipoReserva { get; set; }
        public Guid ZonaId { get; set; }
        public string ZonaNombre { get; set; } = string.Empty;
        public int NumComensales { get; set; }
        public EstadoReserva Estado { get; set; }
        public string? Notas { get; set; }
    }

    public class CalendarioReservaDto
    {
        public int MaxSemanasReserva { get; set; }
        public int MaxPuestosPorReserva { get; set; }
        public IReadOnlyCollection<int> DiasNoLaborables { get; set; } = [];
        public IReadOnlyCollection<TurnoDiaDto> TurnosLaborables { get; set; } = [];
        public IReadOnlyCollection<string> DiasEspecialesNoLaborables { get; set; } = [];
        public IReadOnlyCollection<string> DiasFestivos { get; set; } = [];
        public IReadOnlyCollection<string> DiasFullReserva { get; set; } = [];
        public IReadOnlyCollection<ZonaRestauranteDto> ZonasRestaurante { get; set; } = [];
    }

    public class TurnoDiaDto
    {
        public int Dia { get; set; }
        public IReadOnlyCollection<TurnoLaboralDto> Turnos { get; set; } = [];
    }

    public class TurnoLaboralDto
    {
        public string Codigo { get; set; } = string.Empty;
        public string HoraInicio { get; set; } = string.Empty;
        public string HoraFin { get; set; } = string.Empty;
    }

    public class ZonaRestauranteDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public int Capacidad { get; set; }
    }

    public class ReservaExistenteDto
    {
        public string Fecha { get; set; } = string.Empty;
        public string Hora { get; set; } = string.Empty;
        public int PuestosReservados { get; set; }
        public string CodigoZona { get; set; } = string.Empty;
    }

    public class GuardarReservaPublicaDto
    {
        public string NombreCliente { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public string Hora { get; set; } = string.Empty;
        public int NumeroPersonas { get; set; }
        public string? TelefonoContacto { get; set; }
        public string? EmailContacto { get; set; }
        public string? Notas { get; set; }
        public string CodigoZona { get; set; } = string.Empty;
    }
}
