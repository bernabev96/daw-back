using System.ComponentModel.DataAnnotations;

namespace daw_back.DTOs.Plato
{
    public class SubirImagenPlatoDto
    {
        [Required]
        public IFormFile Archivo { get; set; } = null!;
    }
}
