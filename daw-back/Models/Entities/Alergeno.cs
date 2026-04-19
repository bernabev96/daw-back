using System.ComponentModel.DataAnnotations;

namespace daw_back.Models.Entities
{
    public class Alergeno
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string NombreEs { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string NombreEn { get; set; } = string.Empty;

        public int OrdenMostrado { get; set; }
        public bool EstaActivo { get; set; } = true;

        public ICollection<AlergenoPlato> AlergenosPlatos { get; set; } = [];
    }
}
