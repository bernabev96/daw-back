using daw_back.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace daw_back.Controllers.Public
{
    /// <summary>
    /// Endpoints públicos de salud para comprobar disponibilidad de la API.
    /// </summary>
    [ApiController]
    [Route("api/public/salud")]
    public class SaludController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SaludController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Comprueba que la API está levantada.
        /// </summary>
        [HttpGet]
        public IActionResult EstadoApi()
        {
            return Ok(new
            {
                status = "ok",
                service = "daw-back",
                timestamp = DateTimeOffset.UtcNow
            });
        }

        /// <summary>
        /// Comprueba conexión con base de datos.
        /// </summary>
        [HttpGet("db")]
        public async Task<IActionResult> EstadoBaseDatos(CancellationToken cancellationToken = default)
        {
            var conectada = await _context.Database.CanConnectAsync(cancellationToken);

            if (!conectada)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    status = "error",
                    database = "unavailable",
                    timestamp = DateTimeOffset.UtcNow
                });
            }

            return Ok(new
            {
                status = "ok",
                database = "available",
                timestamp = DateTimeOffset.UtcNow
            });
        }
    }
}
