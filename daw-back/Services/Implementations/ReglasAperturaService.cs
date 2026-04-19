using daw_back.Data;
using daw_back.DTOs.Common;
using daw_back.DTOs.ReglasApertura;
using daw_back.Models.Entities;
using daw_back.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace daw_back.Services.Implementations
{
    public class ReglasAperturaService : IReglasAperturaService
    {
        private readonly AppDbContext _context;

        public ReglasAperturaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<ReglaAperturaDto>> ObtenerReglasAsync(int pageNumber, int pageSize, bool? estaActivo, DayOfWeek? diaSemana, CancellationToken cancellationToken = default)
        {
            var pagina = Math.Max(1, pageNumber);
            var tamano = Math.Clamp(pageSize, 1, 100);

            var query = _context.ReglasApertura
                .AsNoTracking()
                .AsQueryable();

            if (estaActivo.HasValue)
            {
                query = query.Where(x => x.EstaActivo == estaActivo.Value);
            }

            if (diaSemana.HasValue)
            {
                query = query.Where(x => x.DiaSemana == diaSemana.Value);
            }

            query = query
                .OrderBy(x => x.DiaSemana)
                .ThenBy(x => x.TipoServicio)
                .ThenBy(x => x.HorarioApertura);

            var totalItems = await query.CountAsync(cancellationToken);
            var reglas = await query
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync(cancellationToken);

            return new PagedResultDto<ReglaAperturaDto>
            {
                Items = reglas.Select(Mapear).ToArray(),
                TotalItems = totalItems,
                PageNumber = pagina,
                PageSize = tamano
            };
        }

        public async Task<ReglaAperturaDto> ObtenerReglaPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var regla = await _context.ReglasApertura
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException("La regla de apertura indicada no existe.");

            return Mapear(regla);
        }

        public async Task<ReglaAperturaDto> CrearReglaAsync(CrearReglaAperturaDto dto, CancellationToken cancellationToken = default)
        {
            ValidarFranjaHoraria(dto.HorarioApertura, dto.HorarioCierre);

            var regla = new ReglasApertura
            {
                Id = Guid.NewGuid(),
                DiaSemana = dto.DiaSemana,
                TipoServicio = dto.TipoServicio,
                HorarioApertura = dto.HorarioApertura,
                HorarioCierre = dto.HorarioCierre,
                EstaActivo = dto.EstaActivo,
                CreadoEl = DateTime.UtcNow,
                ModificadoEl = DateTime.UtcNow
            };

            _context.ReglasApertura.Add(regla);
            await _context.SaveChangesAsync(cancellationToken);

            return Mapear(regla);
        }

        public async Task<ReglaAperturaDto> ActualizarReglaAsync(Guid id, ModificarReglaAperturaDto dto, CancellationToken cancellationToken = default)
        {
            var regla = await _context.ReglasApertura
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException("La regla de apertura indicada no existe.");

            var diaObjetivo = dto.DiaSemana ?? regla.DiaSemana;
            var tipoObjetivo = dto.TipoServicio ?? regla.TipoServicio;
            var aperturaObjetivo = dto.HorarioApertura ?? regla.HorarioApertura;
            var cierreObjetivo = dto.HorarioCierre ?? regla.HorarioCierre;

            ValidarFranjaHoraria(aperturaObjetivo, cierreObjetivo);

            regla.DiaSemana = diaObjetivo;
            regla.TipoServicio = tipoObjetivo;
            regla.HorarioApertura = aperturaObjetivo;
            regla.HorarioCierre = cierreObjetivo;

            if (dto.EstaActivo.HasValue)
            {
                regla.EstaActivo = dto.EstaActivo.Value;
            }

            regla.ModificadoEl = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return Mapear(regla);
        }

        public async Task EliminarReglaAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var regla = await _context.ReglasApertura
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException("La regla de apertura indicada no existe.");

            _context.ReglasApertura.Remove(regla);
            await _context.SaveChangesAsync(cancellationToken);
        }

        private static void ValidarFranjaHoraria(TimeOnly apertura, TimeOnly cierre)
        {
            if (apertura >= cierre)
            {
                throw new InvalidOperationException("La hora de apertura debe ser menor que la hora de cierre.");
            }
        }

        private static ReglaAperturaDto Mapear(ReglasApertura regla)
        {
            return new ReglaAperturaDto
            {
                Id = regla.Id,
                DiaSemana = regla.DiaSemana,
                TipoServicio = regla.TipoServicio,
                HorarioApertura = regla.HorarioApertura,
                HorarioCierre = regla.HorarioCierre,
                EstaActivo = regla.EstaActivo
            };
        }
    }
}
