using System.ComponentModel.DataAnnotations;

namespace daw_back.DTOs.Categoria
{
    public class ModificarCategoriaDto
    {
        public int? NumOrdenacion { get; set; }

        public bool? EstaActivo { get; set; }

        [MinLength(1)]
        public ICollection<CategoriaTraduccionDto>? Traducciones { get; set; } = [];
    }
}
