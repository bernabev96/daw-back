using System.ComponentModel.DataAnnotations;

namespace daw_back.Models.Entities
{
    public class Plato
    {
        public Guid Id { get; set; }

        public Guid CategoriaId { get; set; }
        public Categoria Categoria { get; set; } = null!;

        public Guid SubcategoriaId { get; set; }
        public Subcategoria Subcategoria { get; set; } = null!;

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Precio { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public bool EstaActivo { get; set; } = true;
        public DateTime CreadoEl { get; set; } = DateTime.UtcNow;
        public DateTime ModificadoEl { get; set; } = DateTime.UtcNow;

        public ICollection<PlatoTraduccion> Traducciones { get; set; } = [];
        public ICollection<AlergenoPlato> AlergenosPlatos { get; set; } = [];
    }
}
