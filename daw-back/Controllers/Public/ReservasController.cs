using daw_back.DTOs.Reservas;
using daw_back.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace daw_back.Controllers.Public
{
    /// <summary>
    /// Endpoints públicos para creación y gestión de reservas por código.
    /// </summary>
    [ApiController]
    [Route("api/reservas")]
    public class ReservasController : ControllerBase
    {
        private readonly IReservasService _reservasService;

        public ReservasController(IReservasService reservasService)
        {
            _reservasService = reservasService;
        }

        /// <summary>
        /// Devuelve la configuración de calendario necesaria para la pantalla de nueva reserva.
        /// </summary>
        [HttpGet("/api/public/nuevaReserva")]
        public async Task<IActionResult> ObtenerCalendarioNuevaReserva(CancellationToken cancellationToken = default)
        {
            var calendario = await _reservasService.ObtenerCalendarioNuevaReservaAsync(cancellationToken);
            return Ok(calendario);
        }

        /// <summary>
        /// Devuelve reservas existentes agrupadas por fecha/hora/zona para seleccionar horario.
        /// </summary>
        [HttpGet("/api/public/seleccionHorario")]
        public async Task<IActionResult> ObtenerSeleccionHorario([FromQuery] string? fecha, [FromQuery] string? codigoZona, CancellationToken cancellationToken = default)
        {
            var reservas = await _reservasService.ObtenerSeleccionHorarioAsync(fecha, codigoZona, cancellationToken);
            return Ok(reservas);
        }

        /// <summary>
        /// Guarda una reserva pública adaptando el contrato del front al modelo interno.
        /// </summary>
        [HttpPost("/api/public/guardarReserva")]
        public async Task<IActionResult> GuardarReserva([FromBody] GuardarReservaPublicaDto dto, CancellationToken cancellationToken = default)
        {
            var reserva = await _reservasService.GuardarReservaPublicaAsync(dto, cancellationToken);
            return Ok(reserva);
        }

        /// <summary>
        /// Crea una nueva reserva si cumple reglas de apertura y capacidad.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CrearReserva([FromBody] CrearReservasDto dto, CancellationToken cancellationToken = default)
        {
            var reserva = await _reservasService.CrearReservaAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(ObtenerReservaPorCodigo), new { codigoReserva = reserva.CodigoReserva }, reserva);
        }

        /// <summary>
        /// Consulta una reserva por código usando email o teléfono del cliente.
        /// </summary>
        [HttpGet("{codigoReserva}")]
        public async Task<IActionResult> ObtenerReservaPorCodigo(
            [FromRoute] string codigoReserva,
            [FromQuery] string? email,
            [FromQuery] string? telefono,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(telefono))
            {
                return BadRequest(new { message = "Debes indicar email o teléfono para consultar la reserva." });
            }

            var reserva = await _reservasService.ObtenerReservaPorCodigoAsync(codigoReserva, email, telefono, cancellationToken);
            return Ok(reserva);
        }

        /// <summary>
        /// Modifica una reserva existente validando identidad con email o teléfono.
        /// </summary>
        [HttpPut("{codigoReserva}")]
        public async Task<IActionResult> ActualizarReserva(
            [FromRoute] string codigoReserva,
            [FromBody] ModificarReservasDto dto,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(dto.EmailCliente) && string.IsNullOrWhiteSpace(dto.TelefonoCliente))
            {
                return BadRequest(new { message = "Debes indicar email o teléfono para modificar la reserva." });
            }

            var reserva = await _reservasService.ActualizarReservaAsync(codigoReserva, dto.EmailCliente, dto.TelefonoCliente, dto, cancellationToken);
            return Ok(reserva);
        }

        /// <summary>
        /// Cancela una reserva validando identidad con email o teléfono.
        /// </summary>
        [HttpDelete("{codigoReserva}")]
        public async Task<IActionResult> CancelarReserva(
            [FromRoute] string codigoReserva,
            [FromBody] AccesoReservaDto? dto,
            CancellationToken cancellationToken = default)
        {
            if (dto is null || (string.IsNullOrWhiteSpace(dto.Email) && string.IsNullOrWhiteSpace(dto.Telefono)))
            {
                return BadRequest(new { message = "Debes indicar email o teléfono para cancelar la reserva." });
            }

            await _reservasService.CancelarReservaAsync(codigoReserva, dto.Email, dto.Telefono, cancellationToken);
            return NoContent();
        }

        /// <summary>
        /// Datos mínimos de identificación para operar sobre una reserva por código.
        /// </summary>
        public class AccesoReservaDto
        {
            public string? Email { get; set; }
            public string? Telefono { get; set; }
        }
    }
}
