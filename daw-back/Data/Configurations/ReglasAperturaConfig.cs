using daw_back.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace daw_back.Data.Configurations
{
    public class ReglasAperturaConfig : IEntityTypeConfiguration<ReglasApertura>
    {
        public void Configure(EntityTypeBuilder<ReglasApertura> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.DiaSemana)
                .IsRequired();

            builder.Property(x => x.TipoServicio)
                .IsRequired();

            builder.Property(x => x.HorarioApertura)
                .IsRequired();

            builder.Property(x => x.HorarioCierre)
                .IsRequired();

            builder.Property(x => x.CreadoEl)
                .IsRequired();

            builder.Property(x => x.ModificadoEl)
                .IsRequired();

            builder.HasIndex(x => new { x.DiaSemana, x.TipoServicio })
                .HasDatabaseName("IX_ReglasApertura_DiaSemana_TipoServicio");
        }
    }
}
