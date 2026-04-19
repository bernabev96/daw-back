using daw_back.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace daw_back.Data.Configurations
{
    public class AlergenoConfig : IEntityTypeConfiguration<Alergeno>
    {
        public void Configure(EntityTypeBuilder<Alergeno> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Codigo)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.NombreEs)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.NombreEn)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(x => x.Codigo)
                .IsUnique();

            builder.HasMany(x => x.AlergenosPlatos)
                .WithOne(x => x.Alergeno)
                .HasForeignKey(x => x.AlergenoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
