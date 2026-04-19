using daw_back.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace daw_back.Data.Configurations
{
    public class SubcategoriaConfig : IEntityTypeConfiguration<Subcategoria>
    {
        public void Configure(EntityTypeBuilder<Subcategoria> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.NumOrdenacion)
                .IsRequired();

            builder.Property(x => x.CreadoEl)
                .IsRequired();

            builder.Property(x => x.ModificadoEl)
                .IsRequired();

            builder.HasOne(x => x.Categoria)
                .WithMany(x => x.Subcategorias)
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Platos)
                .WithOne(x => x.Subcategoria)
                .HasForeignKey(x => x.SubcategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Traducciones)
                .WithOne(x => x.Subcategoria)
                .HasForeignKey(x => x.SubcategoriaId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
