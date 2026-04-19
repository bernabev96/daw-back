using daw_back.DTOs.ReglasApertura;
using daw_back.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace daw_back.Controllers.Admin
{
    /// <summary>
    /// Endpoints de administración para gestionar reglas de apertura del restaurante.
    /// </summary>
    [ApiController]
    [Authorize(Roles = "Admin,Manager")]
    [Route("api/admin/reglasapertura")]
    public class ReglasAperturaController : ControllerBase
    {
        private readonly IReglasAperturaService _reglasAperturaService;

        public ReglasAperturaController(IReglasAperturaService reglasAperturaService)
        {
            _reglasAperturaService = reglasAperturaService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerReglas(
            [FromQuery] bool? estaActivo,
            [FromQuery] DayOfWeek? diaSemana,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var resultado = await _reglasAperturaService.ObtenerReglasAsync(pageNumber, pageSize, estaActivo, diaSemana, cancellationToken);
            return Ok(resultado);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> ObtenerReglaPorId([FromRoute] Guid id, CancellationToken cancellationToken = default)
        {
            var regla = await _reglasAperturaService.ObtenerReglaPorIdAsync(id, cancellationToken);
            return Ok(regla);
        }

        [HttpPost]
        public async Task<IActionResult> CrearRegla([FromBody] CrearReglaAperturaDto dto, CancellationToken cancellationToken = default)
        {
            var regla = await _reglasAperturaService.CrearReglaAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(ObtenerReglaPorId), new { id = regla.Id }, regla);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> ActualizarRegla([FromRoute] Guid id, [FromBody] ModificarReglaAperturaDto dto, CancellationToken cancellationToken = default)
        {
            var regla = await _reglasAperturaService.ActualizarReglaAsync(id, dto, cancellationToken);
            return Ok(regla);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> EliminarRegla([FromRoute] Guid id, CancellationToken cancellationToken = default)
        {
            await _reglasAperturaService.EliminarReglaAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
