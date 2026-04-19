using daw_back.DTOs.Categoria;
using daw_back.DTOs.Common;

namespace daw_back.Services.Interfaces
{
    public interface ICategoriaService
    {
        Task<PagedResultDto<CategoriaDto>> ObtenerCategoriasAsync(int pageNumber, int pageSize, bool? estaActivo, CancellationToken cancellationToken = default);
        Task<CategoriaDto> ObtenerCategoriaPorIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<CategoriaDto> CrearCategoriaAsync(CrearCategoriaDto dto, CancellationToken cancellationToken = default);
        Task<CategoriaDto> ActualizarCategoriaAsync(Guid id, ModificarCategoriaDto dto, CancellationToken cancellationToken = default);
        Task EliminarCategoriaAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
