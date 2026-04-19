using daw_back.DTOs.Reservas;
using daw_back.Models.Enums;
using daw_back.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace daw_back.Controllers.Admin
{
    /// <summary>
    /// Endpoints de administración para supervisar y gestionar reservas.
    /// </summary>
    [ApiController]
    [Authorize(Roles = "Admin,Manager")]
    [Route("api/admin/reservas")]
    public class ReservasController : ControllerBase
    {
        private readonly IReservasService _reservasService;

        public ReservasController(IReservasService reservasService)
        {
            _reservasService = reservasService;
        }

        /// <summary>
        /// Obtiene un listado paginado de reservas con filtros por estado, tipo y rango de fechas.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ObtenerReservas(
            [FromQuery] EstadoReserva? estado,
            [FromQuery] TipoReserva? tipoReserva,
            [FromQuery] DateTime? desde,
            [FromQuery] DateTime? hasta,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var resultado = await _reservasService.ObtenerReservasAdminAsync(pageNumber, pageSize, estado, tipoReserva, desde, hasta, cancellationToken);
            return Ok(resultado);
        }

        /// <summary>
        /// Obtiene el detalle de una reserva por código, sin requerir datos de contacto en administración.
        /// </summary>
        [HttpGet("{codigoReserva}")]
        public async Task<IActionResult> ObtenerReservaPorCodigo([FromRoute] string codigoReserva, CancellationToken cancellationToken = default)
        {
            var reserva = await _reservasService.ObtenerReservaPorCodigoAdminAsync(codigoReserva, cancellationToken);
            return Ok(reserva);
        }

        /// <summary>
        /// Actualiza una reserva existente por su código.
        /// </summary>
        [HttpPut("{codigoReserva}")]
        public async Task<IActionResult> ActualizarReserva([FromRoute] string codigoReserva, [FromBody] ModificarReservasDto dto, CancellationToken cancellationToken = default)
        {
            var reserva = await _reservasService.ActualizarReservaAdminAsync(codigoReserva, dto, cancellationToken);
            return Ok(reserva);
        }

        /// <summary>
        /// Cancela una reserva por código.
        /// </summary>
        [HttpDelete("{codigoReserva}")]
        public async Task<IActionResult> CancelarReserva([FromRoute] string codigoReserva, CancellationToken cancellationToken = default)
        {
            await _reservasService.CancelarReservaAdminAsync(codigoReserva, cancellationToken);
            return NoContent();
        }
    }
}
