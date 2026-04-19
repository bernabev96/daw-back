using System.Security.Cryptography;

namespace daw_back.Helpers
{
    public class GenerarCodigosReservas
    {
        private const string CaracteresPermitidos = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        private const int LongitudCodigo = 6;
        private const string Prefijo = "RES-";

        public string GenerarCodigo()
        {
            Span<char> buffer = stackalloc char[LongitudCodigo];

            for (var i = 0; i < buffer.Length; i++)
            {
                var index = RandomNumberGenerator.GetInt32(CaracteresPermitidos.Length);
                buffer[i] = CaracteresPermitidos[index];
            }

            return $"{Prefijo}{new string(buffer)}";
        }
    }
}
