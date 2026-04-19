namespace daw_back.Models.Entities
{
    public class Subcategoria
    {
        public Guid Id { get; set; }

        public Guid CategoriaId { get; set; }
        public Categoria Categoria { get; set; } = null!;

        public int NumOrdenacion { get; set; }
        public bool EstaActivo { get; set; } = true;
        public DateTime CreadoEl { get; set; } = DateTime.UtcNow;
        public DateTime ModificadoEl { get; set; } = DateTime.UtcNow;

        public ICollection<Plato> Platos { get; set; } = [];
        public ICollection<SubcategoriaTraduccion> Traducciones { get; set; } = [];
    }
}
