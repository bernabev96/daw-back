using daw_back.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace daw_back.Data.Configurations
{
    public class PlatoTraduccionConfig : IEntityTypeConfiguration<PlatoTraduccion>
    {
        public void Configure(EntityTypeBuilder<PlatoTraduccion> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Descripcion)
                .HasMaxLength(500);

            builder.HasIndex(x => new { x.PlatoId, x.IdiomaId })
                .IsUnique()
                .HasDatabaseName("IX_PlatoTraduccion_PlatoId_IdiomaId");

            builder.HasOne(x => x.Plato)
                .WithMany(x => x.Traducciones)
                .HasForeignKey(x => x.PlatoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Idioma)
                .WithMany(x => x.PlatoTraducciones)
                .HasForeignKey(x => x.IdiomaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
