namespace daw_back.DTOs.Categoria
{
    public class CategoriaDto
    {
        public Guid Id { get; set; }
        public int NumOrdenacion { get; set; }
        public bool EstaActivo { get; set; }
        public IReadOnlyCollection<CategoriaTraduccionDto> Traducciones { get; set; } = [];
    }
}
