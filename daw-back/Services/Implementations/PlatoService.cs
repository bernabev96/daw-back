using daw_back.Data;
using daw_back.DTOs.Common;
using daw_back.DTOs.Plato;
using daw_back.Helpers;
using daw_back.Mappings;
using daw_back.Models.Entities;
using daw_back.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace daw_back.Services.Implementations
{
    public class PlatoService : IPlatoService
    {
        private const string IdiomaPorDefecto = "es";
        private const long TamanoMaximoImagenBytes = 5 * 1024 * 1024;
        private static readonly HashSet<string> ExtensionesPermitidas = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        private readonly AppDbContext _context;
        private readonly IdiomaHelper _idiomaHelper;
        private readonly IAlmacenarFicheroLocalService _almacenarFicheroLocalService;

        public PlatoService(AppDbContext context, IdiomaHelper idiomaHelper, IAlmacenarFicheroLocalService almacenarFicheroLocalService)
        {
            _context = context;
            _idiomaHelper = idiomaHelper;
            _almacenarFicheroLocalService = almacenarFicheroLocalService;
        }

        public async Task<PagedResultDto<PlatoDto>> ObtenerPlatosAsync(int pageNumber, int pageSize, Guid? categoriaId, string? nombre, string? ordenarPor, bool ascendente, string? idioma, bool? estaActivo = null, CancellationToken cancellationToken = default)
        {
            var idiomaEfectivo = await ObtenerIdiomaEfectivoAsync(idioma, cancellationToken);

            var platos = await _context.Platos
                .AsNoTracking()
                .Include(x => x.Traducciones)
                    .ThenInclude(x => x.Idioma)
                .Include(x => x.Categoria)
                    .ThenInclude(x => x.Traducciones)
                        .ThenInclude(x => x.Idioma)
                .Include(x => x.Subcategoria)
                    .ThenInclude(x => x.Traducciones)
                        .ThenInclude(x => x.Idioma)
                .Include(x => x.AlergenosPlatos)
                    .ThenInclude(x => x.Alergeno)
                .Where(x => (!categoriaId.HasValue || x.CategoriaId == categoriaId.Value)
                    && (!estaActivo.HasValue || x.EstaActivo == estaActivo.Value))
                .ToListAsync(cancellationToken);

            IEnumerable<Plato> filtrados = platos;

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                var termino = nombre.Trim();
                filtrados = filtrados.Where(x => ObtenerNombrePlato(x, idiomaEfectivo).Contains(termino, StringComparison.OrdinalIgnoreCase));
            }

            filtrados = ordenarPor?.ToLowerInvariant() switch
            {
                "precio" => ascendente ? filtrados.OrderBy(x => x.Precio).ThenBy(x => ObtenerNombrePlato(x, idiomaEfectivo)) : filtrados.OrderByDescending(x => x.Precio).ThenByDescending(x => ObtenerNombrePlato(x, idiomaEfectivo)),
                _ => ascendente ? filtrados.OrderBy(x => ObtenerNombrePlato(x, idiomaEfectivo)).ThenBy(x => x.Precio) : filtrados.OrderByDescending(x => ObtenerNombrePlato(x, idiomaEfectivo)).ThenByDescending(x => x.Precio)
            };

            var totalItems = filtrados.Count();
            var pagina = Math.Max(1, pageNumber);
            var tamano = Math.Clamp(pageSize, 1, 100);

            var items = filtrados
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .Select(x => PlatoMapper.ToDto(
                    x,
                    ObtenerNombrePlato(x, idiomaEfectivo),
                    ObtenerNombreCategoria(x, idiomaEfectivo),
                    ObtenerNombreSubcategoria(x, idiomaEfectivo),
                    x.AlergenosPlatos.Select(ap => new AlergenoResumenDto
                    {
                        Id = ap.AlergenoId,
                        Nombre = ObtenerNombreAlergeno(ap.Alergeno, idiomaEfectivo)
                    })))
                .ToList();

            return new PagedResultDto<PlatoDto>
            {
                Items = items,
                TotalItems = totalItems,
                PageNumber = pagina,
                PageSize = tamano
            };
        }

        public async Task<PlatoDto> ObtenerPlatoPorIdAsync(Guid id, string? idioma, CancellationToken cancellationToken = default)
        {
            var idiomaEfectivo = await ObtenerIdiomaEfectivoAsync(idioma, cancellationToken);
            var plato = await ObtenerPlatoConRelacionesAsync(id, cancellationToken);

            return PlatoMapper.ToDto(
                plato,
                ObtenerNombrePlato(plato, idiomaEfectivo),
                ObtenerNombreCategoria(plato, idiomaEfectivo),
                ObtenerNombreSubcategoria(plato, idiomaEfectivo),
                plato.AlergenosPlatos.Select(ap => new AlergenoResumenDto
                {
                    Id = ap.AlergenoId,
                    Nombre = ObtenerNombreAlergeno(ap.Alergeno, idiomaEfectivo)
                }));
        }

        public async Task<PlatoDto> CrearPlatoAsync(CrearPlatoDto dto, CancellationToken cancellationToken = default)
        {
            var categoria = await _context.Categorias.FirstOrDefaultAsync(x => x.Id == dto.CategoriaId, cancellationToken)
                ?? throw new KeyNotFoundException("La categoría indicada no existe.");

            var subcategoria = await _context.Subcategorias.FirstOrDefaultAsync(x => x.Id == dto.SubcategoriaId, cancellationToken)
                ?? throw new KeyNotFoundException("La subcategoría indicada no existe.");

            if (subcategoria.CategoriaId != categoria.Id)
            {
                throw new InvalidOperationException("La subcategoría no pertenece a la categoría indicada.");
            }

            await AsegurarIdiomaExisteAsync(dto.IdiomaId, cancellationToken);
            var alergenos = await ObtenerAlergenosAsync(dto.AlergenoIds, cancellationToken);

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var plato = new Plato
            {
                Id = Guid.NewGuid(),
                CategoriaId = dto.CategoriaId,
                SubcategoriaId = dto.SubcategoriaId,
                Precio = dto.Precio,
                ImageUrl = dto.ImageUrl,
                EstaActivo = dto.EstaActivo,
                CreadoEl = DateTime.UtcNow,
                ModificadoEl = DateTime.UtcNow
            };

            _context.Platos.Add(plato);
            await _context.SaveChangesAsync(cancellationToken);

            _context.PlatoTraducciones.Add(new PlatoTraduccion
            {
                Id = Guid.NewGuid(),
                PlatoId = plato.Id,
                IdiomaId = dto.IdiomaId,
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion
            });

            foreach (var alergeno in alergenos)
            {
                _context.AlergenosPlatos.Add(new AlergenoPlato
                {
                    PlatoId = plato.Id,
                    AlergenoId = alergeno.Id
                });
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await ObtenerPlatoPorIdAsync(plato.Id, IdiomaPorDefecto, cancellationToken);
        }

        public async Task<PlatoDto> ActualizarPlatoAsync(Guid id, ModificarPlatoDto dto, CancellationToken cancellationToken = default)
        {
            var plato = await _context.Platos
                .Include(x => x.Traducciones)
                .Include(x => x.AlergenosPlatos)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException("El plato indicado no existe.");

            var categoriaObjetivoId = dto.CategoriaId ?? plato.CategoriaId;
            var subcategoriaObjetivoId = dto.SubcategoriaId ?? plato.SubcategoriaId;

            if (categoriaObjetivoId != plato.CategoriaId || subcategoriaObjetivoId != plato.SubcategoriaId)
            {
                var categoria = await _context.Categorias.FirstOrDefaultAsync(x => x.Id == categoriaObjetivoId, cancellationToken)
                    ?? throw new KeyNotFoundException("La categoría indicada no existe.");

                var subcategoria = await _context.Subcategorias.FirstOrDefaultAsync(x => x.Id == subcategoriaObjetivoId, cancellationToken)
                    ?? throw new KeyNotFoundException("La subcategoría indicada no existe.");

                if (subcategoria.CategoriaId != categoria.Id)
                {
                    throw new InvalidOperationException("La subcategoría no pertenece a la categoría indicada.");
                }

                plato.CategoriaId = categoriaObjetivoId;
                plato.SubcategoriaId = subcategoriaObjetivoId;
            }

            if (dto.Precio.HasValue)
            {
                plato.Precio = dto.Precio.Value;
            }

            if (dto.ImageUrl is not null)
            {
                plato.ImageUrl = dto.ImageUrl;
            }

            if (dto.EstaActivo.HasValue)
            {
                plato.EstaActivo = dto.EstaActivo.Value;
            }

            if (!string.IsNullOrWhiteSpace(dto.Nombre) || dto.Descripcion is not null)
            {
                var idiomaId = dto.IdiomaId ?? await ObtenerIdiomaPorDefectoIdAsync(cancellationToken);
                await AsegurarIdiomaExisteAsync(idiomaId, cancellationToken);

                var traduccion = plato.Traducciones.FirstOrDefault(x => x.IdiomaId == idiomaId);
                if (traduccion is null)
                {
                    traduccion = new PlatoTraduccion
                    {
                        Id = Guid.NewGuid(),
                        PlatoId = plato.Id,
                        IdiomaId = idiomaId
                    };
                    plato.Traducciones.Add(traduccion);
                }

                if (!string.IsNullOrWhiteSpace(dto.Nombre))
                {
                    traduccion.Nombre = dto.Nombre;
                }

                if (dto.Descripcion is not null)
                {
                    traduccion.Descripcion = dto.Descripcion;
                }
            }

            if (dto.AlergenoIds is not null)
            {
                var alergenos = await ObtenerAlergenosAsync(dto.AlergenoIds, cancellationToken);

                _context.AlergenosPlatos.RemoveRange(plato.AlergenosPlatos);
                await _context.SaveChangesAsync(cancellationToken);

                foreach (var alergeno in alergenos)
                {
                    _context.AlergenosPlatos.Add(new AlergenoPlato
                    {
                        PlatoId = plato.Id,
                        AlergenoId = alergeno.Id
                    });
                }
            }

            plato.ModificadoEl = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);

            return await ObtenerPlatoPorIdAsync(plato.Id, IdiomaPorDefecto, cancellationToken);
        }

        public async Task<PlatoDto> ReemplazarImagenAsync(Guid id, IFormFile archivo, string? idioma = null, CancellationToken cancellationToken = default)
        {
            ValidarImagen(archivo);

            var plato = await _context.Platos.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException("El plato indicado no existe.");

            var rutaAnterior = plato.ImageUrl;
            var nuevaRuta = await _almacenarFicheroLocalService.GuardarArchivoAsync(archivo, "images/platos", cancellationToken);

            plato.ImageUrl = nuevaRuta;
            plato.ModificadoEl = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);

            if (!string.IsNullOrWhiteSpace(rutaAnterior))
            {
                await _almacenarFicheroLocalService.EliminarArchivoAsync(rutaAnterior, cancellationToken);
            }

            return await ObtenerPlatoPorIdAsync(id, idioma ?? IdiomaPorDefecto, cancellationToken);
        }

        public async Task EliminarPlatoAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var plato = await _context.Platos.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException("El plato indicado no existe.");

            _context.Platos.Remove(plato);
            await _context.SaveChangesAsync(cancellationToken);
        }

        private static void ValidarImagen(IFormFile? archivo)
        {
            if (archivo is null || archivo.Length == 0)
            {
                throw new ArgumentException("Debes enviar un archivo de imagen válido.");
            }

            if (archivo.Length > TamanoMaximoImagenBytes)
            {
                throw new InvalidOperationException("El tamaño máximo permitido para la imagen es 5MB.");
            }

            var extension = Path.GetExtension(archivo.FileName);
            if (string.IsNullOrWhiteSpace(extension) || !ExtensionesPermitidas.Contains(extension))
            {
                throw new InvalidOperationException("Formato de imagen no permitido. Solo se aceptan .jpg, .jpeg, .png y .webp.");
            }
        }

        private async Task<Plato> ObtenerPlatoConRelacionesAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Platos
                .AsNoTracking()
                .Include(x => x.Traducciones)
                    .ThenInclude(x => x.Idioma)
                .Include(x => x.Categoria)
                    .ThenInclude(x => x.Traducciones)
                        .ThenInclude(x => x.Idioma)
                .Include(x => x.Subcategoria)
                    .ThenInclude(x => x.Traducciones)
                        .ThenInclude(x => x.Idioma)
                .Include(x => x.AlergenosPlatos)
                    .ThenInclude(x => x.Alergeno)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException("El plato indicado no existe.");
        }

        private async Task<string> ObtenerIdiomaEfectivoAsync(string? idioma, CancellationToken cancellationToken)
        {
            var codigo = _idiomaHelper.ObtenerIdiomaEfectivo(idioma);
            var idiomaExiste = await _context.Idiomas.AnyAsync(x => x.Codigo == codigo && x.EstaActivo, cancellationToken);
            return idiomaExiste ? codigo : IdiomaPorDefecto;
        }

        private static string ObtenerNombrePlato(Plato plato, string idioma)
        {
            return ObtenerTextoTraducido(plato.Traducciones.Select(x => (x.Nombre, x.Idioma.Codigo)), idioma);
        }

        private static string ObtenerNombreCategoria(Plato plato, string idioma)
        {
            return ObtenerTextoTraducido(plato.Categoria.Traducciones.Select(x => (x.Nombre, x.Idioma.Codigo)), idioma);
        }

        private static string ObtenerNombreSubcategoria(Plato plato, string idioma)
        {
            return ObtenerTextoTraducido(plato.Subcategoria.Traducciones.Select(x => (x.Nombre, x.Idioma.Codigo)), idioma);
        }

        private static string ObtenerTextoTraducido(IEnumerable<(string Nombre, string CodigoIdioma)> traducciones, string idioma)
        {
            // Regla de internacionalización del MVP:
            // 1) idioma solicitado por query
            // 2) fallback automático a español
            // 3) primera traducción disponible si faltan datos
            var traduccion = traducciones.FirstOrDefault(x => string.Equals(x.CodigoIdioma, idioma, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(traduccion.Nombre))
            {
                return traduccion.Nombre;
            }

            traduccion = traducciones.FirstOrDefault(x => string.Equals(x.CodigoIdioma, IdiomaPorDefecto, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(traduccion.Nombre))
            {
                return traduccion.Nombre;
            }

            return traducciones.FirstOrDefault().Nombre ?? string.Empty;
        }

        private static string ObtenerNombreAlergeno(Alergeno alergeno, string idioma)
        {
            return string.Equals(idioma, IdiomaPorDefecto, StringComparison.OrdinalIgnoreCase)
                ? alergeno.NombreEs
                : alergeno.NombreEn;
        }

        private async Task<List<Alergeno>> ObtenerAlergenosAsync(IEnumerable<Guid> alergenoIds, CancellationToken cancellationToken)
        {
            var ids = alergenoIds.Distinct().ToArray();
            if (ids.Length == 0)
            {
                return [];
            }

            var alergenos = await _context.Alergenos
                .Where(x => ids.Contains(x.Id))
                .ToListAsync(cancellationToken);

            if (alergenos.Count != ids.Length)
            {
                throw new KeyNotFoundException("Uno o varios alérgenos indicados no existen.");
            }

            return alergenos;
        }

        private async Task<Guid> ObtenerIdiomaPorDefectoIdAsync(CancellationToken cancellationToken)
        {
            var idioma = await _context.Idiomas
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Codigo == IdiomaPorDefecto && x.EstaActivo, cancellationToken)
                ?? throw new KeyNotFoundException("El idioma por defecto no existe o no está activo.");

            return idioma.Id;
        }

        private async Task AsegurarIdiomaExisteAsync(Guid idiomaId, CancellationToken cancellationToken)
        {
            var existe = await _context.Idiomas.AnyAsync(x => x.Id == idiomaId && x.EstaActivo, cancellationToken);
            if (!existe)
            {
                throw new KeyNotFoundException("El idioma indicado no existe.");
            }
        }
    }
}
