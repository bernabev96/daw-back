using daw_back.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace daw_back.Data.Configurations
{
    public class ZonaTraduccionConfig : IEntityTypeConfiguration<ZonaTraduccion>
    {
        public void Configure(EntityTypeBuilder<ZonaTraduccion> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Descripcion)
                .HasMaxLength(500);

            builder.HasIndex(x => new { x.ZonaId, x.IdiomaId })
                .IsUnique()
                .HasDatabaseName("IX_ZonaTraduccion_ZonaId_IdiomaId");

            builder.HasOne(x => x.Zona)
                .WithMany(x => x.Traducciones)
                .HasForeignKey(x => x.ZonaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Idioma)
                .WithMany(x => x.ZonaTraducciones)
                .HasForeignKey(x => x.IdiomaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
