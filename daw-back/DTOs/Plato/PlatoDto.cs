namespace daw_back.DTOs.Plato
{
    public class PlatoDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
        public string SubcategoriaNombre { get; set; } = string.Empty;
        public IReadOnlyCollection<AlergenoResumenDto> Alergenos { get; set; } = [];
    }
}
