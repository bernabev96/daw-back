using System.ComponentModel.DataAnnotations;

namespace daw_back.Models.Entities
{
    public class Zona
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(30)]
        public string Codigo { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int Capacidad { get; set; }

        public int NumOrdenacion { get; set; }
        public bool EstaActivo { get; set; } = true;
        public DateTime CreadoEl { get; set; } = DateTime.UtcNow;
        public DateTime ModificadoEl { get; set; } = DateTime.UtcNow;

        public ICollection<ZonaTraduccion> Traducciones { get; set; } = [];
        public ICollection<Reserva> Reservas { get; set; } = [];
    }
}
