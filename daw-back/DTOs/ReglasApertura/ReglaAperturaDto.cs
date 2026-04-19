using daw_back.Models.Enums;

namespace daw_back.DTOs.ReglasApertura
{
    public class ReglaAperturaDto
    {
        public Guid Id { get; set; }
        public DayOfWeek DiaSemana { get; set; }
        public TipoReserva TipoServicio { get; set; }
        public TimeOnly HorarioApertura { get; set; }
        public TimeOnly HorarioCierre { get; set; }
        public bool EstaActivo { get; set; }
    }
}
