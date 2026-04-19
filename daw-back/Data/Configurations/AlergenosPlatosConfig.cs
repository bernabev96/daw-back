using daw_back.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace daw_back.Data.Configurations
{
    public class AlergenoplatoConfig : IEntityTypeConfiguration<AlergenoPlato>
    {
        public void Configure(EntityTypeBuilder<AlergenoPlato> builder)
        {
            builder.HasKey(x => new { x.PlatoId, x.AlergenoId });

            builder.HasOne(x => x.Plato)
                .WithMany(x => x.AlergenosPlatos)
                .HasForeignKey(x => x.PlatoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Alergeno)
                .WithMany(x => x.AlergenosPlatos)
                .HasForeignKey(x => x.AlergenoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
