using System.ComponentModel.DataAnnotations;

namespace daw_back.DTOs.Categoria
{
    public class CrearCategoriaDto
    {
        [Required]
        public int NumOrdenacion { get; set; }

        public bool EstaActivo { get; set; } = true;

        [Required]
        [MinLength(1)]
        public ICollection<CategoriaTraduccionDto> Traducciones { get; set; } = [];
    }
}
