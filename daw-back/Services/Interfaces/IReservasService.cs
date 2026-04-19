using daw_back.DTOs.Common;
using daw_back.DTOs.Reservas;
using daw_back.Models.Enums;

namespace daw_back.Services.Interfaces
{
    public interface IReservasService
    {
        Task<CalendarioReservaDto> ObtenerCalendarioNuevaReservaAsync(CancellationToken cancellationToken = default);
        Task<IReadOnlyCollection<ReservaExistenteDto>> ObtenerSeleccionHorarioAsync(string? fecha = null, string? codigoZona = null, CancellationToken cancellationToken = default);
        Task<ReservasDto> GuardarReservaPublicaAsync(GuardarReservaPublicaDto dto, CancellationToken cancellationToken = default);

        Task<PagedResultDto<ReservasDto>> ObtenerReservasAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<ReservasDto> CrearReservaAsync(CrearReservasDto dto, CancellationToken cancellationToken = default);
        Task<ReservaDetalleDto> ObtenerReservaPorCodigoAsync(string codigoReserva, string? email, string? telefono, CancellationToken cancellationToken = default);
        Task<ReservasDto> ActualizarReservaAsync(string codigoReserva, string? email, string? telefono, ModificarReservasDto dto, CancellationToken cancellationToken = default);
        Task CancelarReservaAsync(string codigoReserva, string? email, string? telefono, CancellationToken cancellationToken = default);

        Task<PagedResultDto<ReservasDto>> ObtenerReservasAdminAsync(int pageNumber, int pageSize, EstadoReserva? estado, TipoReserva? tipoReserva, DateTime? desde, DateTime? hasta, CancellationToken cancellationToken = default);
        Task<ReservaDetalleDto> ObtenerReservaPorCodigoAdminAsync(string codigoReserva, CancellationToken cancellationToken = default);
        Task<ReservasDto> ActualizarReservaAdminAsync(string codigoReserva, ModificarReservasDto dto, CancellationToken cancellationToken = default);
        Task CancelarReservaAdminAsync(string codigoReserva, CancellationToken cancellationToken = default);
    }
}
