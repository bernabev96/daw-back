using daw_back.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace daw_back.Data.Configurations
{
    public class ZonaConfig : IEntityTypeConfiguration<Zona>
    {
        public void Configure(EntityTypeBuilder<Zona> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Codigo)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(x => x.Capacidad)
                .IsRequired();

            builder.Property(x => x.NumOrdenacion)
                .IsRequired();

            builder.Property(x => x.CreadoEl)
                .IsRequired();

            builder.Property(x => x.ModificadoEl)
                .IsRequired();

            builder.HasIndex(x => x.Codigo)
                .IsUnique();

            builder.HasMany(x => x.Traducciones)
                .WithOne(x => x.Zona)
                .HasForeignKey(x => x.ZonaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Reservas)
                .WithOne(x => x.Zona)
                .HasForeignKey(x => x.ZonaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
