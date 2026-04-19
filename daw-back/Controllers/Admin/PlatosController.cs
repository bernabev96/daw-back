using daw_back.DTOs.Plato;
using daw_back.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace daw_back.Controllers.Admin
{
    /// <summary>
    /// Endpoints de administración para gestionar platos del menú.
    /// </summary>
    [ApiController]
    [Authorize(Roles = "Admin,Manager")]
    [Route("api/admin/platos")]
    public class PlatosController : ControllerBase
    {
        private readonly IPlatoService _platoService;

        public PlatosController(IPlatoService platoService)
        {
            _platoService = platoService;
        }

        /// <summary>
        /// Devuelve un listado paginado de platos con filtros de administración.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ObtenerPlatos(
            [FromQuery] string? idioma,
            [FromQuery] Guid? categoriaId,
            [FromQuery] string? nombre,
            [FromQuery] string? ordenarPor,
            [FromQuery] bool ascendente = true,
            [FromQuery] bool? estaActivo = null,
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
                estaActivo,
                cancellationToken);

            return Ok(resultado);
        }

        /// <summary>
        /// Devuelve el detalle de un plato por identificador.
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> ObtenerPlatoPorId([FromRoute] Guid id, [FromQuery] string? idioma, CancellationToken cancellationToken = default)
        {
            var plato = await _platoService.ObtenerPlatoPorIdAsync(id, idioma, cancellationToken);
            return Ok(plato);
        }

        /// <summary>
        /// Crea un plato nuevo junto con su traducción y alérgenos asociados.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CrearPlato([FromBody] CrearPlatoDto dto, CancellationToken cancellationToken = default)
        {
            var plato = await _platoService.CrearPlatoAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(ObtenerPlatoPorId), new { id = plato.Id, idioma = "es" }, plato);
        }

        /// <summary>
        /// Actualiza un plato existente y reemplaza su conjunto de alérgenos.
        /// </summary>
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> ActualizarPlato([FromRoute] Guid id, [FromBody] ModificarPlatoDto dto, CancellationToken cancellationToken = default)
        {
            var plato = await _platoService.ActualizarPlatoAsync(id, dto, cancellationToken);
            return Ok(plato);
        }

        /// <summary>
        /// Reemplaza la imagen de un plato validando tamaño y formato.
        /// </summary>
        [HttpPost("{id:guid}/imagen")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SubirImagen([FromRoute] Guid id, [FromForm] SubirImagenPlatoDto dto, [FromQuery] string? idioma, CancellationToken cancellationToken = default)
        {
            var plato = await _platoService.ReemplazarImagenAsync(id, dto.Archivo, idioma, cancellationToken);
            return Ok(plato);
        }

        /// <summary>
        /// Elimina un plato del catálogo.
        /// </summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> EliminarPlato([FromRoute] Guid id, CancellationToken cancellationToken = default)
        {
            await _platoService.EliminarPlatoAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
