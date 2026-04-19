using daw_back.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace daw_back.Data.Configurations
{
    public class SubcategoriaTraduccionConfig : IEntityTypeConfiguration<SubcategoriaTraduccion>
    {
        public void Configure(EntityTypeBuilder<SubcategoriaTraduccion> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Descripcion)
                .HasMaxLength(500);

            builder.HasIndex(x => new { x.SubcategoriaId, x.IdiomaId })
                .IsUnique()
                .HasDatabaseName("IX_SubcategoriaTraduccion_SubcategoriaId_IdiomaId");

            builder.HasOne(x => x.Subcategoria)
                .WithMany(x => x.Traducciones)
                .HasForeignKey(x => x.SubcategoriaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Idioma)
                .WithMany(x => x.SubcategoriaTraducciones)
                .HasForeignKey(x => x.IdiomaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
