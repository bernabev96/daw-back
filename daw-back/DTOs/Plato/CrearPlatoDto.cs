using System.ComponentModel.DataAnnotations;

namespace daw_back.DTOs.Plato
{
    public class CrearPlatoDto
    {
        [Required]
        public Guid CategoriaId { get; set; }

        [Required]
        public Guid SubcategoriaId { get; set; }

        [Required]
        public Guid IdiomaId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Precio { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public bool EstaActivo { get; set; } = true;

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descripcion { get; set; }

        public ICollection<Guid> AlergenoIds { get; set; } = [];
    }
}
