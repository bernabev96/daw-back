namespace daw_back.Models.Entities
{
    public class AlergenoPlato
    {
        public Guid PlatoId { get; set; }
        public Plato Plato { get; set; } = null!;

        public Guid AlergenoId { get; set; }
        public Alergeno Alergeno { get; set; } = null!;
    }
}
