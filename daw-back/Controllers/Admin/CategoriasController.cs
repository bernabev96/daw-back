using daw_back.DTOs.Categoria;
using daw_back.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace daw_back.Controllers.Admin
{
    /// <summary>
    /// Endpoints de administración para gestionar categorías y sus traducciones.
    /// </summary>
    [ApiController]
    [Authorize(Roles = "Admin,Manager")]
    [Route("api/admin/categorias")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerCategorias(
            [FromQuery] bool? estaActivo,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var resultado = await _categoriaService.ObtenerCategoriasAsync(pageNumber, pageSize, estaActivo, cancellationToken);
            return Ok(resultado);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> ObtenerCategoriaPorId([FromRoute] Guid id, CancellationToken cancellationToken = default)
        {
            var categoria = await _categoriaService.ObtenerCategoriaPorIdAsync(id, cancellationToken);
            return Ok(categoria);
        }

        [HttpPost]
        public async Task<IActionResult> CrearCategoria([FromBody] CrearCategoriaDto dto, CancellationToken cancellationToken = default)
        {
            var categoria = await _categoriaService.CrearCategoriaAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(ObtenerCategoriaPorId), new { id = categoria.Id }, categoria);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> ActualizarCategoria([FromRoute] Guid id, [FromBody] ModificarCategoriaDto dto, CancellationToken cancellationToken = default)
        {
            var categoria = await _categoriaService.ActualizarCategoriaAsync(id, dto, cancellationToken);
            return Ok(categoria);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> EliminarCategoria([FromRoute] Guid id, CancellationToken cancellationToken = default)
        {
            await _categoriaService.EliminarCategoriaAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
