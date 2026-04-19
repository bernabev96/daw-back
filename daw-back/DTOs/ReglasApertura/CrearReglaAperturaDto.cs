using System.ComponentModel.DataAnnotations;
using daw_back.Models.Enums;

namespace daw_back.DTOs.ReglasApertura
{
    public class CrearReglaAperturaDto
    {
        [Required]
        public DayOfWeek DiaSemana { get; set; }

        [Required]
        public TipoReserva TipoServicio { get; set; }

        [Required]
        public TimeOnly HorarioApertura { get; set; }

        [Required]
        public TimeOnly HorarioCierre { get; set; }

        public bool EstaActivo { get; set; } = true;
    }
}
