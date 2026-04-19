using daw_back.DTOs.Auth;
using daw_back.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace daw_back.Controllers.Admin
{
    /// <summary>
    /// Endpoints de autenticación para usuarios de administración.
    /// </summary>
    [ApiController]
    [Route("api/admin/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Inicia sesión y devuelve un token JWT para consumir endpoints privados.
        /// </summary>
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken cancellationToken = default)
        {
            var respuesta = await _authService.LoginAsync(dto, cancellationToken);
            return Ok(respuesta);
        }
    }
}
