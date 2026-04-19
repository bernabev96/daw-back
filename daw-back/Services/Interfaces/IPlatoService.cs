using daw_back.DTOs.Common;
using daw_back.DTOs.Plato;

namespace daw_back.Services.Interfaces
{
    public interface IPlatoService
    {
        Task<PagedResultDto<PlatoDto>> ObtenerPlatosAsync(int pageNumber, int pageSize, Guid? categoriaId, string? nombre, string? ordenarPor, bool ascendente, string? idioma, bool? estaActivo = null, CancellationToken cancellationToken = default);
        Task<PlatoDto> ObtenerPlatoPorIdAsync(Guid id, string? idioma, CancellationToken cancellationToken = default);
        Task<PlatoDto> CrearPlatoAsync(CrearPlatoDto dto, CancellationToken cancellationToken = default);
        Task<PlatoDto> ActualizarPlatoAsync(Guid id, ModificarPlatoDto dto, CancellationToken cancellationToken = default);
        Task<PlatoDto> ReemplazarImagenAsync(Guid id, IFormFile archivo, string? idioma = null, CancellationToken cancellationToken = default);
        Task EliminarPlatoAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
