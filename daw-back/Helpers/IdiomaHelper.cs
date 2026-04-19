namespace daw_back.Helpers
{
    public class IdiomaHelper
    {
        public const string IdiomaPorDefecto = "es";

        public string ObtenerIdiomaEfectivo(string? idiomaSolicitado)
        {
            if (string.IsNullOrWhiteSpace(idiomaSolicitado))
            {
                return IdiomaPorDefecto;
            }

            return idiomaSolicitado.Trim().ToLowerInvariant();
        }

        public string ObtenerIdiomaConFallback(Func<string, bool> existeIdioma, string? idiomaSolicitado)
        {
            var idioma = ObtenerIdiomaEfectivo(idiomaSolicitado);
            return existeIdioma(idioma) ? idioma : IdiomaPorDefecto;
        }
    }
}
