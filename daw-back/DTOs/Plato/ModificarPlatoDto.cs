using System.ComponentModel.DataAnnotations;

namespace daw_back.DTOs.Plato
{
    public class ModificarPlatoDto
    {
        public Guid? CategoriaId { get; set; }

        public Guid? SubcategoriaId { get; set; }

        public Guid? IdiomaId { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal? Precio { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public bool? EstaActivo { get; set; }

        [StringLength(100)]
        public string? Nombre { get; set; }

        [StringLength(500)]
        public string? Descripcion { get; set; }

        public ICollection<Guid>? AlergenoIds { get; set; }
    }
}
