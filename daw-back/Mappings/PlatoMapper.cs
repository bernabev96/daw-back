using daw_back.DTOs.Plato;
using daw_back.Models.Entities;

namespace daw_back.Mappings
{
    public static class PlatoMapper
    {
        public static PlatoDto ToDto(Plato plato, string nombre, string categoriaNombre, string subcategoriaNombre, IEnumerable<AlergenoResumenDto> alergenos)
        {
            return new PlatoDto
            {
                Id = plato.Id,
                Nombre = nombre,
                Precio = plato.Precio,
                CategoriaNombre = categoriaNombre,
                SubcategoriaNombre = subcategoriaNombre,
                Alergenos = alergenos.ToArray()
            };
        }
    }
}
