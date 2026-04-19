using daw_back.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace daw_back.Data.Configurations
{
    public class CategoriaTraduccionConfig : IEntityTypeConfiguration<CategoriaTraduccion>
    {
        public void Configure(EntityTypeBuilder<CategoriaTraduccion> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Descripcion)
                .HasMaxLength(500);

            builder.HasIndex(x => new { x.CategoriaId, x.IdiomaId })
                .IsUnique()
                .HasDatabaseName("IX_CategoriaTraduccion_CategoriaId_IdiomaId");

            builder.HasOne(x => x.Categoria)
                .WithMany(x => x.Traducciones)
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Idioma)
                .WithMany(x => x.CategoriaTraducciones)
                .HasForeignKey(x => x.IdiomaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
