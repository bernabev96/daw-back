using daw_back.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace daw_back.Data.Configurations
{
    public class PlatoConfig : IEntityTypeConfiguration<Plato>
    {
        public void Configure(EntityTypeBuilder<Plato> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Precio)
                .IsRequired()
                .HasPrecision(10, 2);

            builder.Property(x => x.ImageUrl)
                .HasMaxLength(500);

            builder.Property(x => x.CreadoEl)
                .IsRequired();

            builder.Property(x => x.ModificadoEl)
                .IsRequired();

            builder.HasOne(x => x.Categoria)
                .WithMany()
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Subcategoria)
                .WithMany(x => x.Platos)
                .HasForeignKey(x => x.SubcategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Traducciones)
                .WithOne(x => x.Plato)
                .HasForeignKey(x => x.PlatoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.AlergenosPlatos)
                .WithOne(x => x.Plato)
                .HasForeignKey(x => x.PlatoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
