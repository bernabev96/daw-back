namespace daw_back.Services.Interfaces
{
    public interface IAlmacenarFicheroLocalService
    {
        Task<string> GuardarArchivoAsync(IFormFile archivo, string carpetaDestino, CancellationToken cancellationToken = default);
        Task EliminarArchivoAsync(string? rutaRelativa, CancellationToken cancellationToken = default);
    }
}
