using daw_back.Models.Enums;

namespace daw_back.Helpers
{
    public class TipoReservaHelper
    {
        public bool TryParse(string? valor, out TipoReserva tipoReserva)
        {
            tipoReserva = default;

            if (string.IsNullOrWhiteSpace(valor))
            {
                return false;
            }

            return Enum.TryParse(valor, ignoreCase: true, out tipoReserva)
                && Enum.IsDefined(typeof(TipoReserva), tipoReserva);
        }
    }
}
