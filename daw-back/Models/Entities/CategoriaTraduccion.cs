using System.ComponentModel.DataAnnotations;

namespace daw_back.Models.Entities
{
    public class CategoriaTraduccion
    {
        public Guid Id { get; set; }

        public Guid CategoriaId { get; set; }
        public Categoria Categoria { get; set; } = null!;

        public Guid IdiomaId { get; set; }
        public Idioma Idioma { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descripcion { get; set; }
    }
}
