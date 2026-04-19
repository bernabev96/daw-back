using daw_back.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace daw_back.Controllers.Public
{
    /// <summary>
    /// Endpoints públicos para consultar el menú del restaurante.
    /// </summary>
    [ApiController]
    [Route("api/menu")]
    public class MenuController : ControllerBase
    {
        private readonly IPlatoService _platoService;

        public MenuController(IPlatoService platoService)
        {
            _platoService = platoService;
        }

        /// <summary>
        /// Devuelve un listado paginado de platos aplicando idioma, filtro y ordenación.
        /// </summary>
        [HttpGet("platos")]
        public async Task<IActionResult> ObtenerPlatos(
            [FromQuery] string? idioma,
            [FromQuery] Guid? categoriaId,
            [FromQuery] string? nombre,
            [FromQuery] string? ordenarPor,
            [FromQuery] bool ascendente = true,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var resultado = await _platoService.ObtenerPlatosAsync(
                pageNumber,
                pageSize,
                categoriaId,
                nombre,
                ordenarPor,
                ascendente,
                idioma,
                null,
                cancellationToken);

            return Ok(resultado);
        }

        /// <summary>
        /// Devuelve el detalle de un plato por identificador.
        /// </summary>
        [HttpGet("platos/{id:guid}")]
        public async Task<IActionResult> ObtenerPlatoPorId([FromRoute] Guid id, [FromQuery] string? idioma, CancellationToken cancellationToken = default)
        {
            var plato = await _platoService.ObtenerPlatoPorIdAsync(id, idioma, cancellationToken);
            return Ok(plato);
        }
    }
}
