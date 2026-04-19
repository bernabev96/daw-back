namespace daw_back.Models.Entities
{
    public class Categoria
    {
        public Guid Id { get; set; }
        public int NumOrdenacion { get; set; }
        public bool EstaActivo { get; set; } = true;
        public DateTime CreadoEl { get; set; } = DateTime.UtcNow;
        public DateTime ModificadoEl { get; set; } = DateTime.UtcNow;

        public ICollection<Subcategoria> Subcategorias { get; set; } = [];
        public ICollection<CategoriaTraduccion> Traducciones { get; set; } = [];
    }
}
