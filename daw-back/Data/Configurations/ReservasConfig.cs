using daw_back.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace daw_back.Data.Configurations
{
    public class ReservaConfig : IEntityTypeConfiguration<Reserva>
    {
        public void Configure(EntityTypeBuilder<Reserva> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CodigoReserva)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(x => x.NombreCliente)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.EmailCliente)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.TelefonoCliente)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.HorarioReserva)
                .IsRequired();

            builder.Property(x => x.TipoReserva)
                .IsRequired();

            builder.Property(x => x.NumComensales)
                .IsRequired();

            builder.Property(x => x.Estado)
                .IsRequired();

            builder.Property(x => x.Notas)
                .HasMaxLength(500);

            builder.Property(x => x.CreadoEl)
                .IsRequired();

            builder.Property(x => x.ModificadoEl)
                .IsRequired();

            builder.HasIndex(x => x.CodigoReserva)
                .IsUnique();

            builder.HasOne(x => x.Zona)
                .WithMany(x => x.Reservas)
                .HasForeignKey(x => x.ZonaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
