using daw_back.DTOs.Auth;

namespace daw_back.Services.Interfaces
{
    public interface IAuthService
    {
        Task<RespuestaAuthDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);
    }
}
