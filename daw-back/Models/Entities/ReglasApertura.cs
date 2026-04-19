using System.ComponentModel.DataAnnotations;
using daw_back.Models.Enums;

namespace daw_back.Models.Entities
{
    public class ReglasApertura
    {
        public Guid Id { get; set; }

        [Required]
        public DayOfWeek DiaSemana { get; set; }

        [Required]
        public TipoReserva TipoServicio { get; set; }

        [Required]
        public TimeOnly HorarioApertura { get; set; }

        [Required]
        public TimeOnly HorarioCierre { get; set; }

        public bool EstaActivo { get; set; } = true;
        public DateTime CreadoEl { get; set; } = DateTime.UtcNow;
        public DateTime ModificadoEl { get; set; } = DateTime.UtcNow;
    }
}
