using daw_back.Data;
using daw_back.DTOs.Auth;
using daw_back.Models.Entities;
using daw_back.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace daw_back.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<UsuarioAdmin> _passwordHasher = new();

        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<RespuestaAuthDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
        {
            var usuario = await _context.UsuariosAdmin
                .FirstOrDefaultAsync(x => x.Email == dto.Email && x.EstaActivo, cancellationToken)
                ?? throw new UnauthorizedAccessException("Credenciales inválidas.");

            var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.PasswordHash, dto.Password);
            if (resultado == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Credenciales inválidas.");
            }

            return GenerarRespuestaAuth(usuario);
        }

        private RespuestaAuthDto GenerarRespuestaAuth(UsuarioAdmin usuario)
        {
            var issuer = _configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("La configuración 'Jwt:Issuer' no está definida.");
            var audience = _configuration["Jwt:Audience"] ?? throw new InvalidOperationException("La configuración 'Jwt:Audience' no está definida.");
            var key = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("La configuración 'Jwt:Key' no está definida.");
            var expiresMinutes = _configuration.GetValue("Jwt:ExpiresMinutes", 120);
            var expires = DateTime.UtcNow.AddMinutes(expiresMinutes);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, usuario.Email),
                new(ClaimTypes.Role, usuario.Rol.ToString()),
                new(ClaimTypes.Name, usuario.Nombre)
            };

            var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(issuer, audience, claims, expires: expires, signingCredentials: credentials);

            return new RespuestaAuthDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiraEn = expires,
                UsuarioId = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Rol = usuario.Rol.ToString()
            };
        }
    }
}
