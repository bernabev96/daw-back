using daw_back.DTOs.Categoria;
using daw_back.Models.Entities;

namespace daw_back.Mappings
{
    public static class CategoriaMapper
    {
        public static CategoriaDto ToDto(Categoria categoria)
        {
            return new CategoriaDto
            {
                Id = categoria.Id,
                NumOrdenacion = categoria.NumOrdenacion,
                EstaActivo = categoria.EstaActivo,
                Traducciones = categoria.Traducciones
                    .OrderBy(x => x.Idioma.Codigo)
                    .Select(x => new CategoriaTraduccionDto
                    {
                        IdiomaId = x.IdiomaId,
                        IdiomaCodigo = x.Idioma.Codigo,
                        Nombre = x.Nombre,
                        Descripcion = x.Descripcion
                    })
                    .ToArray()
            };
        }
    }
}
