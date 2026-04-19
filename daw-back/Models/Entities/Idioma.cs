namespace daw_back.Models.Entities
{
    public class Idioma
    {
        public Guid Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public bool EstaActivo { get; set; } = true;

        public ICollection<CategoriaTraduccion> CategoriaTraducciones { get; set; } = [];
        public ICollection<SubcategoriaTraduccion> SubcategoriaTraducciones { get; set; } = [];
        public ICollection<PlatoTraduccion> PlatoTraducciones { get; set; } = [];
        public ICollection<ZonaTraduccion> ZonaTraducciones { get; set; } = [];
    }
}
