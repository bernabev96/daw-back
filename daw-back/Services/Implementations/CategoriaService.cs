using daw_back.Data;
using daw_back.DTOs.Categoria;
using daw_back.DTOs.Common;
using daw_back.Mappings;
using daw_back.Models.Entities;
using daw_back.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace daw_back.Services.Implementations
{
    public class CategoriaService : ICategoriaService
    {
        private readonly AppDbContext _context;

        public CategoriaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<CategoriaDto>> ObtenerCategoriasAsync(int pageNumber, int pageSize, bool? estaActivo, CancellationToken cancellationToken = default)
        {
            var pagina = Math.Max(1, pageNumber);
            var tamano = Math.Clamp(pageSize, 1, 100);

            var query = _context.Categorias
                .AsNoTracking()
                .Include(x => x.Traducciones)
                    .ThenInclude(x => x.Idioma)
                .AsQueryable();

            if (estaActivo.HasValue)
            {
                query = query.Where(x => x.EstaActivo == estaActivo.Value);
            }

            query = query.OrderBy(x => x.NumOrdenacion).ThenBy(x => x.Id);

            var totalItems = await query.CountAsync(cancellationToken);
            var categorias = await query
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync(cancellationToken);

            return new PagedResultDto<CategoriaDto>
            {
                Items = categorias.Select(CategoriaMapper.ToDto).ToArray(),
                TotalItems = totalItems,
                PageNumber = pagina,
                PageSize = tamano
            };
        }

        public async Task<CategoriaDto> ObtenerCategoriaPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var categoria = await ObtenerCategoriaConTraduccionesAsync(id, cancellationToken);
            return CategoriaMapper.ToDto(categoria);
        }

        public async Task<CategoriaDto> CrearCategoriaAsync(CrearCategoriaDto dto, CancellationToken cancellationToken = default)
        {
            ValidarTraducciones(dto.Traducciones);
            await ValidarIdiomasExistenAsync(dto.Traducciones.Select(x => x.IdiomaId), cancellationToken);

            var categoria = new Categoria
            {
                Id = Guid.NewGuid(),
                NumOrdenacion = dto.NumOrdenacion,
                EstaActivo = dto.EstaActivo,
                CreadoEl = DateTime.UtcNow,
                ModificadoEl = DateTime.UtcNow,
                Traducciones = dto.Traducciones.Select(t => new CategoriaTraduccion
                {
                    Id = Guid.NewGuid(),
                    IdiomaId = t.IdiomaId,
                    Nombre = t.Nombre.Trim(),
                    Descripcion = t.Descripcion?.Trim()
                }).ToList()
            };

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync(cancellationToken);

            var creada = await ObtenerCategoriaConTraduccionesAsync(categoria.Id, cancellationToken);
            return CategoriaMapper.ToDto(creada);
        }

        public async Task<CategoriaDto> ActualizarCategoriaAsync(Guid id, ModificarCategoriaDto dto, CancellationToken cancellationToken = default)
        {
            var categoria = await _context.Categorias
                .Include(x => x.Traducciones)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException("La categoría indicada no existe.");

            if (dto.NumOrdenacion.HasValue)
            {
                categoria.NumOrdenacion = dto.NumOrdenacion.Value;
            }

            if (dto.EstaActivo.HasValue)
            {
                categoria.EstaActivo = dto.EstaActivo.Value;
            }

            if (dto.Traducciones is not null)
            {
                ValidarTraducciones(dto.Traducciones);
                await ValidarIdiomasExistenAsync(dto.Traducciones.Select(x => x.IdiomaId), cancellationToken);

                var traduccionesPorIdioma = categoria.Traducciones.ToDictionary(x => x.IdiomaId, x => x);

                foreach (var traduccionDto in dto.Traducciones)
                {
                    if (traduccionesPorIdioma.TryGetValue(traduccionDto.IdiomaId, out var traduccionExistente))
                    {
                        traduccionExistente.Nombre = traduccionDto.Nombre.Trim();
                        traduccionExistente.Descripcion = traduccionDto.Descripcion?.Trim();
                    }
                    else
                    {
                        categoria.Traducciones.Add(new CategoriaTraduccion
                        {
                            Id = Guid.NewGuid(),
                            CategoriaId = categoria.Id,
                            IdiomaId = traduccionDto.IdiomaId,
                            Nombre = traduccionDto.Nombre.Trim(),
                            Descripcion = traduccionDto.Descripcion?.Trim()
                        });
                    }
                }
            }

            categoria.ModificadoEl = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);

            var actualizada = await ObtenerCategoriaConTraduccionesAsync(id, cancellationToken);
            return CategoriaMapper.ToDto(actualizada);
        }

        public async Task EliminarCategoriaAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException("La categoría indicada no existe.");

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync(cancellationToken);
        }

        private async Task<Categoria> ObtenerCategoriaConTraduccionesAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Categorias
                .AsNoTracking()
                .Include(x => x.Traducciones)
                    .ThenInclude(x => x.Idioma)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException("La categoría indicada no existe.");
        }

        private static void ValidarTraducciones(IEnumerable<CategoriaTraduccionDto> traducciones)
        {
            var lista = traducciones.ToList();
            if (lista.Count == 0)
            {
                throw new ArgumentException("Debes enviar al menos una traducción para la categoría.");
            }

            var duplicados = lista
                .GroupBy(x => x.IdiomaId)
                .Where(x => x.Count() > 1)
                .Select(x => x.Key)
                .ToList();

            if (duplicados.Count > 0)
            {
                throw new InvalidOperationException("No puede haber traducciones duplicadas para el mismo idioma.");
            }
        }

        private async Task ValidarIdiomasExistenAsync(IEnumerable<Guid> idiomaIds, CancellationToken cancellationToken)
        {
            var ids = idiomaIds.Distinct().ToArray();
            var existentes = await _context.Idiomas
                .AsNoTracking()
                .Where(x => ids.Contains(x.Id) && x.EstaActivo)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            if (existentes.Count != ids.Length)
            {
                throw new KeyNotFoundException("Uno o varios idiomas indicados no existen o no están activos.");
            }
        }
    }
}
