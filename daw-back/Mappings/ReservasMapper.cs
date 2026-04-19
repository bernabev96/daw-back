using daw_back.DTOs.Reservas;
using daw_back.Models.Entities;

namespace daw_back.Mappings
{
    public static class ReservasMapper
    {
        public static ReservasDto ToDto(Reserva reserva, string zonaNombre)
        {
            return new ReservasDto
            {
                Id = reserva.Id,
                CodigoReserva = reserva.CodigoReserva,
                NombreCliente = reserva.NombreCliente,
                HorarioReserva = reserva.HorarioReserva,
                TipoReserva = reserva.TipoReserva,
                ZonaId = reserva.ZonaId,
                ZonaNombre = zonaNombre,
                NumComensales = reserva.NumComensales,
                Estado = reserva.Estado,
                Notas = reserva.Notas
            };
        }

        public static ReservaDetalleDto ToDetalleDto(Reserva reserva, string zonaNombre)
        {
            return new ReservaDetalleDto
            {
                Id = reserva.Id,
                CodigoReserva = reserva.CodigoReserva,
                NombreCliente = reserva.NombreCliente,
                EmailCliente = reserva.EmailCliente,
                TelefonoCliente = reserva.TelefonoCliente,
                HorarioReserva = reserva.HorarioReserva,
                TipoReserva = reserva.TipoReserva,
                ZonaId = reserva.ZonaId,
                ZonaNombre = zonaNombre,
                NumComensales = reserva.NumComensales,
                Estado = reserva.Estado,
                Notas = reserva.Notas
            };
        }
    }
}
