using daw_back.Data;
using daw_back.DTOs.Common;
using daw_back.DTOs.Reservas;
using daw_back.Helpers;
using daw_back.Mappings;
using daw_back.Models.Entities;
using daw_back.Models.Enums;
using daw_back.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace daw_back.Services.Implementations
{
    public class ReservasService : IReservasService
    {
        private const string IdiomaPorDefecto = "es";
        private readonly AppDbContext _context;
        private readonly GenerarCodigosReservas _generarCodigosReservas;
        private readonly IConfiguration _configuration;

        public ReservasService(AppDbContext context, GenerarCodigosReservas generarCodigosReservas, IConfiguration configuration)
        {
            _context = context;
            _generarCodigosReservas = generarCodigosReservas;
            _configuration = configuration;
        }

        public async Task<CalendarioReservaDto> ObtenerCalendarioNuevaReservaAsync(CancellationToken cancellationToken = default)
        {
            var reglasActivas = await _context.ReglasApertura
                .AsNoTracking()
                .Where(x => x.EstaActivo)
                .OrderBy(x => x.DiaSemana)
                .ThenBy(x => x.HorarioApertura)
                .ToListAsync(cancellationToken);

            var zonas = await _context.Zonas
                .AsNoTracking()
                .Where(x => x.EstaActivo)
                .Include(x => x.Traducciones)
                    .ThenInclude(x => x.Idioma)
                .OrderBy(x => x.NumOrdenacion)
                .ToListAsync(cancellationToken);

            var diasConReglas = reglasActivas
                .Select(x => (int)x.DiaSemana)
                .Distinct()
                .ToHashSet();

            var diasNoLaborables = Enumerable
                .Range(0, 7)
                .Where(x => !diasConReglas.Contains(x))
                .ToArray();

            var turnosLaborables = reglasActivas
                .GroupBy(x => x.DiaSemana)
                .OrderBy(x => x.Key)
                .Select(g => new TurnoDiaDto
                {
                    Dia = (int)g.Key,
                    Turnos = g.Select(r => new TurnoLaboralDto
                    {
                        Codigo = ObtenerCodigoTurno(r.TipoServicio),
                        HoraInicio = r.HorarioApertura.ToString("HH:mm"),
                        HoraFin = r.HorarioCierre.ToString("HH:mm")
                    }).ToArray()
                })
                .ToArray();

            var zonasRestaurante = zonas
                .Select(z => new ZonaRestauranteDto
                {
                    Nombre = ObtenerNombreZona(z),
                    Codigo = z.Codigo,
                    Capacidad = z.Capacidad
                })
                .ToArray();

            return new CalendarioReservaDto
            {
                MaxSemanasReserva = _configuration.GetValue("Reservas:MaxSemanasReserva", 4),
                MaxPuestosPorReserva = _configuration.GetValue("Reservas:MaxPuestosPorReserva", 6),
                DiasNoLaborables = diasNoLaborables,
                TurnosLaborables = turnosLaborables,
                DiasEspecialesNoLaborables = [],
                DiasFestivos = [],
                DiasFullReserva = [],
                ZonasRestaurante = zonasRestaurante
            };
        }

        public async Task<IReadOnlyCollection<ReservaExistenteDto>> ObtenerSeleccionHorarioAsync(string? fecha = null, string? codigoZona = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Reservas
                .AsNoTracking()
                .Where(x => x.Estado != EstadoReserva.Cancelada)
                .Include(x => x.Zona)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(fecha) && DateOnly.TryParse(fecha, out var fechaParseada))
            {
                query = query.Where(x => x.HorarioReserva.Date == fechaParseada.ToDateTime(TimeOnly.MinValue).Date);
            }

            if (!string.IsNullOrWhiteSpace(codigoZona))
            {
                var codigo = codigoZona.Trim();
                query = query.Where(x => x.Zona.Codigo == codigo);
            }

            var reservas = await query.ToListAsync(cancellationToken);

            return reservas
                .GroupBy(x => new
                {
                    Fecha = DateOnly.FromDateTime(x.HorarioReserva),
                    Hora = new TimeOnly(x.HorarioReserva.Hour, x.HorarioReserva.Minute),
                    CodigoZona = x.Zona.Codigo
                })
                .OrderBy(x => x.Key.Fecha)
                .ThenBy(x => x.Key.Hora)
                .Select(g => new ReservaExistenteDto
                {
                    Fecha = g.Key.Fecha.ToString("yyyy-MM-dd"),
                    Hora = g.Key.Hora.ToString("HH:mm"),
                    PuestosReservados = g.Sum(x => x.NumComensales),
                    CodigoZona = g.Key.CodigoZona
                })
                .ToArray();
        }

        public async Task<ReservasDto> GuardarReservaPublicaAsync(GuardarReservaPublicaDto dto, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(dto.NombreCliente))
            {
                throw new ArgumentException("El nombre del cliente es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(dto.CodigoZona))
            {
                throw new ArgumentException("El código de zona es obligatorio.");
            }

            if (!DateOnly.TryParse(dto.Fecha, out var fecha))
            {
                throw new ArgumentException("La fecha no tiene un formato válido. Usa YYYY-MM-DD.");
            }

            if (!TimeOnly.TryParse(dto.Hora, out var hora))
            {
                throw new ArgumentException("La hora no tiene un formato válido. Usa HH:mm.");
            }

            if (dto.NumeroPersonas <= 0)
            {
                throw new ArgumentException("El número de personas debe ser mayor que 0.");
            }

            var zona = await _context.Zonas
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EstaActivo && x.Codigo == dto.CodigoZona.Trim(), cancellationToken)
                ?? throw new KeyNotFoundException("La zona indicada no existe o no está activa.");

            var horarioReserva = fecha.ToDateTime(hora);
            var tipoReserva = await ResolverTipoReservaAsync(horarioReserva, cancellationToken);

            var crearDto = new CrearReservasDto
            {
                NombreCliente = dto.NombreCliente,
                HorarioReserva = horarioReserva,
                TipoReserva = tipoReserva,
                ZonaId = zona.Id,
                NumComensales = dto.NumeroPersonas,
                TelefonoCliente = string.IsNullOrWhiteSpace(dto.TelefonoContacto) ? "000000000" : dto.TelefonoContacto,
                EmailCliente = string.IsNullOrWhiteSpace(dto.EmailContacto) ? $"sin-email-{Guid.NewGuid():N}@reserva.local" : dto.EmailContacto,
                Notas = dto.Notas
            };

            return await CrearReservaAsync(crearDto, cancellationToken);
        }

        public async Task<PagedResultDto<ReservasDto>> ObtenerReservasAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var pagina = Math.Max(1, pageNumber);
            var tamano = Math.Clamp(pageSize, 1, 100);

            var reservas = await _context.Reservas
                .AsNoTracking()
                .Include(x => x.Zona)
                    .ThenInclude(x => x.Traducciones)
                        .ThenInclude(x => x.Idioma)
                .OrderByDescending(x => x.HorarioReserva)
                .ToListAsync(cancellationToken);

            var totalItems = reservas.Count;
            var items = reservas
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .Select(x => ReservasMapper.ToDto(x, ObtenerNombreZona(x.Zona)))
                .ToList();

            return new PagedResultDto<ReservasDto>
            {
                Items = items,
                TotalItems = totalItems,
                PageNumber = pagina,
                PageSize = tamano
            };
        }

        public async Task<PagedResultDto<ReservasDto>> ObtenerReservasAdminAsync(int pageNumber, int pageSize, EstadoReserva? estado, TipoReserva? tipoReserva, DateTime? desde, DateTime? hasta, CancellationToken cancellationToken = default)
        {
            var pagina = Math.Max(1, pageNumber);
            var tamano = Math.Clamp(pageSize, 1, 100);

            var query = _context.Reservas
                .AsNoTracking()
                .Include(x => x.Zona)
                    .ThenInclude(x => x.Traducciones)
                        .ThenInclude(x => x.Idioma)
                .AsQueryable();

            if (estado.HasValue)
            {
                query = query.Where(x => x.Estado == estado.Value);
            }

            if (tipoReserva.HasValue)
            {
                query = query.Where(x => x.TipoReserva == tipoReserva.Value);
            }

            if (desde.HasValue)
            {
                var desdeInicio = desde.Value.Date;
                query = query.Where(x => x.HorarioReserva >= desdeInicio);
            }

            if (hasta.HasValue)
            {
                var hastaExclusiva = hasta.Value.Date.AddDays(1);
                query = query.Where(x => x.HorarioReserva < hastaExclusiva);
            }

            query = query.OrderByDescending(x => x.HorarioReserva);

            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync(cancellationToken);

            return new PagedResultDto<ReservasDto>
            {
                Items = items.Select(x => ReservasMapper.ToDto(x, ObtenerNombreZona(x.Zona))).ToList(),
                TotalItems = totalItems,
                PageNumber = pagina,
                PageSize = tamano
            };
        }

        public async Task<ReservasDto> CrearReservaAsync(CrearReservasDto dto, CancellationToken cancellationToken = default)
        {
            await ValidarHorarioYCapacidadAsync(dto.ZonaId, dto.HorarioReserva, dto.TipoReserva, dto.NumComensales, null, cancellationToken);

            var reserva = new Reserva
            {
                Id = Guid.NewGuid(),
                CodigoReserva = await GenerarCodigoUnicoAsync(cancellationToken),
                NombreCliente = dto.NombreCliente.Trim(),
                EmailCliente = dto.EmailCliente.Trim(),
                TelefonoCliente = dto.TelefonoCliente.Trim(),
                HorarioReserva = dto.HorarioReserva,
                TipoReserva = dto.TipoReserva,
                ZonaId = dto.ZonaId,
                NumComensales = dto.NumComensales,
                Estado = EstadoReserva.Pendiente,
                Notas = dto.Notas?.Trim(),
                CreadoEl = DateTime.UtcNow,
                ModificadoEl = DateTime.UtcNow
            };

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync(cancellationToken);

            return ReservasMapper.ToDto(reserva, await ObtenerNombreZonaAsync(reserva.ZonaId, cancellationToken));
        }

        public async Task<ReservaDetalleDto> ObtenerReservaPorCodigoAsync(string codigoReserva, string? email, string? telefono, CancellationToken cancellationToken = default)
        {
            var reserva = await ObtenerReservaAutenticadaAsync(codigoReserva, email, telefono, cancellationToken);
            return ReservasMapper.ToDetalleDto(reserva, await ObtenerNombreZonaAsync(reserva.ZonaId, cancellationToken));
        }

        public async Task<ReservaDetalleDto> ObtenerReservaPorCodigoAdminAsync(string codigoReserva, CancellationToken cancellationToken = default)
        {
            var reserva = await ObtenerReservaPorCodigoInternoAsync(codigoReserva, cancellationToken);
            return ReservasMapper.ToDetalleDto(reserva, await ObtenerNombreZonaAsync(reserva.ZonaId, cancellationToken));
        }

        public async Task<ReservasDto> ActualizarReservaAsync(string codigoReserva, string? email, string? telefono, ModificarReservasDto dto, CancellationToken cancellationToken = default)
        {
            var reserva = await ObtenerReservaAutenticadaAsync(codigoReserva, email, telefono, cancellationToken);
            return await ActualizarReservaInternaAsync(reserva, dto, cancellationToken);
        }

        public async Task<ReservasDto> ActualizarReservaAdminAsync(string codigoReserva, ModificarReservasDto dto, CancellationToken cancellationToken = default)
        {
            var reserva = await ObtenerReservaPorCodigoInternoAsync(codigoReserva, cancellationToken);
            return await ActualizarReservaInternaAsync(reserva, dto, cancellationToken);
        }

        public async Task CancelarReservaAsync(string codigoReserva, string? email, string? telefono, CancellationToken cancellationToken = default)
        {
            var reserva = await ObtenerReservaAutenticadaAsync(codigoReserva, email, telefono, cancellationToken);
            await CancelarReservaInternaAsync(reserva, cancellationToken);
        }

        public async Task CancelarReservaAdminAsync(string codigoReserva, CancellationToken cancellationToken = default)
        {
            var reserva = await ObtenerReservaPorCodigoInternoAsync(codigoReserva, cancellationToken);
            await CancelarReservaInternaAsync(reserva, cancellationToken);
        }

        private async Task<ReservasDto> ActualizarReservaInternaAsync(Reserva reserva, ModificarReservasDto dto, CancellationToken cancellationToken)
        {
            if (reserva.Estado == EstadoReserva.Cancelada)
            {
                throw new InvalidOperationException("No se puede modificar una reserva cancelada.");
            }

            var zonaObjetivoId = dto.ZonaId ?? reserva.ZonaId;
            var horarioObjetivo = dto.HorarioReserva ?? reserva.HorarioReserva;
            var tipoObjetivo = dto.TipoReserva ?? reserva.TipoReserva;
            var comensalesObjetivo = dto.NumComensales ?? reserva.NumComensales;

            await ValidarHorarioYCapacidadAsync(zonaObjetivoId, horarioObjetivo, tipoObjetivo, comensalesObjetivo, reserva.Id, cancellationToken);

            if (!string.IsNullOrWhiteSpace(dto.NombreCliente))
            {
                reserva.NombreCliente = dto.NombreCliente.Trim();
            }

            if (!string.IsNullOrWhiteSpace(dto.EmailCliente))
            {
                reserva.EmailCliente = dto.EmailCliente.Trim();
            }

            if (!string.IsNullOrWhiteSpace(dto.TelefonoCliente))
            {
                reserva.TelefonoCliente = dto.TelefonoCliente.Trim();
            }

            reserva.HorarioReserva = horarioObjetivo;
            reserva.TipoReserva = tipoObjetivo;
            reserva.ZonaId = zonaObjetivoId;
            reserva.NumComensales = comensalesObjetivo;

            if (dto.Notas is not null)
            {
                reserva.Notas = dto.Notas.Trim();
            }

            reserva.ModificadoEl = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return ReservasMapper.ToDto(reserva, await ObtenerNombreZonaAsync(reserva.ZonaId, cancellationToken));
        }

        private async Task CancelarReservaInternaAsync(Reserva reserva, CancellationToken cancellationToken)
        {
            if (reserva.Estado == EstadoReserva.Cancelada)
            {
                return;
            }

            reserva.Estado = EstadoReserva.Cancelada;
            reserva.CanceladoEl = DateTime.UtcNow;
            reserva.ModificadoEl = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
        }

        private async Task<Reserva> ObtenerReservaPorCodigoInternoAsync(string codigoReserva, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(codigoReserva))
            {
                throw new ArgumentException("El código de reserva es obligatorio.");
            }

            return await _context.Reservas
                .Include(x => x.Zona)
                    .ThenInclude(x => x.Traducciones)
                        .ThenInclude(x => x.Idioma)
                .FirstOrDefaultAsync(x => x.CodigoReserva == codigoReserva.Trim(), cancellationToken)
                ?? throw new KeyNotFoundException("La reserva indicada no existe.");
        }

        private async Task<Reserva> ObtenerReservaAutenticadaAsync(string codigoReserva, string? email, string? telefono, CancellationToken cancellationToken)
        {
            var reserva = await ObtenerReservaPorCodigoInternoAsync(codigoReserva, cancellationToken);

            var emailNormalizado = email?.Trim();
            var telefonoNormalizado = telefono?.Trim();
            var coincideEmail = !string.IsNullOrWhiteSpace(emailNormalizado) && string.Equals(reserva.EmailCliente, emailNormalizado, StringComparison.OrdinalIgnoreCase);
            var coincideTelefono = !string.IsNullOrWhiteSpace(telefonoNormalizado) && string.Equals(reserva.TelefonoCliente, telefonoNormalizado, StringComparison.OrdinalIgnoreCase);

            if (!coincideEmail && !coincideTelefono)
            {
                throw new UnauthorizedAccessException("Los datos de acceso de la reserva no son válidos.");
            }

            return reserva;
        }

        private async Task<TipoReserva> ResolverTipoReservaAsync(DateTime horarioReserva, CancellationToken cancellationToken)
        {
            var diaSemana = horarioReserva.DayOfWeek;
            var hora = TimeOnly.FromDateTime(horarioReserva);

            var regla = await _context.ReglasApertura
                .AsNoTracking()
                .Where(x => x.EstaActivo && x.DiaSemana == diaSemana && x.HorarioApertura <= hora && hora < x.HorarioCierre)
                .OrderBy(x => x.HorarioApertura)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new InvalidOperationException("No existe un turno válido para la fecha y hora indicadas.");

            return regla.TipoServicio;
        }

        private async Task ValidarHorarioYCapacidadAsync(Guid zonaId, DateTime horarioReserva, TipoReserva tipoReserva, int numComensales, Guid? reservaIdExcluida, CancellationToken cancellationToken)
        {
            var zona = await _context.Zonas
                .FirstOrDefaultAsync(x => x.Id == zonaId && x.EstaActivo, cancellationToken)
                ?? throw new KeyNotFoundException("La zona indicada no existe o no está activa.");

            var diaSemana = horarioReserva.Date.DayOfWeek;
            var horaReserva = TimeOnly.FromDateTime(horarioReserva);

            var reglaApertura = await _context.ReglasApertura
                .FirstOrDefaultAsync(x => x.EstaActivo && x.DiaSemana == diaSemana && x.TipoServicio == tipoReserva, cancellationToken)
                ?? throw new InvalidOperationException("No existe una regla de apertura activa para la fecha y tipo de servicio indicados.");

            if (horaReserva < reglaApertura.HorarioApertura || horaReserva >= reglaApertura.HorarioCierre)
            {
                throw new InvalidOperationException("La reserva no se encuentra dentro del horario de apertura permitido.");
            }

            var reservasExistentes = await _context.Reservas
                .AsNoTracking()
                .Where(x => x.ZonaId == zonaId
                    && x.HorarioReserva.Date == horarioReserva.Date
                    && x.TipoReserva == tipoReserva
                    && x.Estado != EstadoReserva.Cancelada
                    && (!reservaIdExcluida.HasValue || x.Id != reservaIdExcluida.Value))
                .ToListAsync(cancellationToken);

            var totalComensales = reservasExistentes.Sum(x => x.NumComensales) + numComensales;
            if (totalComensales > zona.Capacidad)
            {
                throw new InvalidOperationException("La capacidad máxima de la zona se ha superado.");
            }
        }

        private async Task<string> GenerarCodigoUnicoAsync(CancellationToken cancellationToken)
        {
            for (var intento = 0; intento < 20; intento++)
            {
                var codigo = _generarCodigosReservas.GenerarCodigo();
                var existe = await _context.Reservas.AnyAsync(x => x.CodigoReserva == codigo, cancellationToken);
                if (!existe)
                {
                    return codigo;
                }
            }

            throw new InvalidOperationException("No ha sido posible generar un código de reserva único.");
        }

        private async Task<string> ObtenerNombreZonaAsync(Guid zonaId, CancellationToken cancellationToken)
        {
            var zona = await _context.Zonas
                .AsNoTracking()
                .Include(x => x.Traducciones)
                    .ThenInclude(x => x.Idioma)
                .FirstOrDefaultAsync(x => x.Id == zonaId, cancellationToken);

            return zona is null ? string.Empty : ObtenerNombreZona(zona);
        }

        private static string ObtenerNombreZona(Zona zona)
        {
            var traduccionEs = zona.Traducciones.FirstOrDefault(x => string.Equals(x.Idioma.Codigo, IdiomaPorDefecto, StringComparison.OrdinalIgnoreCase));
            if (traduccionEs is not null)
            {
                return traduccionEs.Nombre;
            }

            return zona.Traducciones.FirstOrDefault()?.Nombre ?? string.Empty;
        }

        private static string ObtenerCodigoTurno(TipoReserva tipoReserva)
        {
            return tipoReserva switch
            {
                TipoReserva.Comida => "M",
                TipoReserva.Cena => "T",
                _ => tipoReserva.ToString()[..1].ToUpperInvariant()
            };
        }
    }
}
