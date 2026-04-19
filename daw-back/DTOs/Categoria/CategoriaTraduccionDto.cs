using System.ComponentModel.DataAnnotations;

namespace daw_back.DTOs.Categoria
{
    public class CategoriaTraduccionDto
    {
        [Required]
        public Guid IdiomaId { get; set; }

        public string? IdiomaCodigo { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descripcion { get; set; }
    }
}
