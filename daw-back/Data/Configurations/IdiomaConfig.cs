using daw_back.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace daw_back.Data.Configurations
{
    public class IdiomaConfig : IEntityTypeConfiguration<Idioma>
    {
        public void Configure(EntityTypeBuilder<Idioma> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Codigo)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(x => x.Codigo)
                .IsUnique();

            builder.HasMany(x => x.CategoriaTraducciones)
                .WithOne(x => x.Idioma)
                .HasForeignKey(x => x.IdiomaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.SubcategoriaTraducciones)
                .WithOne(x => x.Idioma)
                .HasForeignKey(x => x.IdiomaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.PlatoTraducciones)
                .WithOne(x => x.Idioma)
                .HasForeignKey(x => x.IdiomaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.ZonaTraducciones)
                .WithOne(x => x.Idioma)
                .HasForeignKey(x => x.IdiomaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
