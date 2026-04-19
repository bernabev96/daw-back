using daw_back.Services.Interfaces;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

namespace daw_back.Services.Implementations
{
    public class AlmacenarFicheroLocalService : IAlmacenarFicheroLocalService
    {
        private readonly IWebHostEnvironment _environment;

        public AlmacenarFicheroLocalService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> GuardarArchivoAsync(IFormFile archivo, string carpetaDestino, CancellationToken cancellationToken = default)
        {
            if (archivo is null || archivo.Length == 0)
            {
                throw new ArgumentException("El archivo no es válido.");
            }

            var carpeta = carpetaDestino.Trim().Trim('/').Trim('\\');
            var directorioRaiz = Path.Combine(_environment.WebRootPath ?? "wwwroot", carpeta);
            Directory.CreateDirectory(directorioRaiz);

            var extension = Path.GetExtension(archivo.FileName);
            var nombreArchivo = $"{Guid.NewGuid():N}{extension}";
            var rutaFisica = Path.Combine(directorioRaiz, nombreArchivo);

            await using var stream = new FileStream(rutaFisica, FileMode.Create);
            await archivo.CopyToAsync(stream, cancellationToken);

            return $"/{carpeta}/{nombreArchivo}";
        }

        public Task EliminarArchivoAsync(string? rutaRelativa, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(rutaRelativa))
            {
                return Task.CompletedTask;
            }

            var rutaNormalizada = rutaRelativa.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var rutaFisica = Path.Combine(_environment.WebRootPath ?? "wwwroot", rutaNormalizada);

            if (File.Exists(rutaFisica))
            {
                File.Delete(rutaFisica);
            }

            return Task.CompletedTask;
        }
    }
}
