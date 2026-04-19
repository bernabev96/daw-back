using daw_back.DTOs.Common;
using daw_back.DTOs.ReglasApertura;

namespace daw_back.Services.Interfaces
{
    public interface IReglasAperturaService
    {
        Task<PagedResultDto<ReglaAperturaDto>> ObtenerReglasAsync(int pageNumber, int pageSize, bool? estaActivo, DayOfWeek? diaSemana, CancellationToken cancellationToken = default);
        Task<ReglaAperturaDto> ObtenerReglaPorIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<ReglaAperturaDto> CrearReglaAsync(CrearReglaAperturaDto dto, CancellationToken cancellationToken = default);
        Task<ReglaAperturaDto> ActualizarReglaAsync(Guid id, ModificarReglaAperturaDto dto, CancellationToken cancellationToken = default);
        Task EliminarReglaAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
