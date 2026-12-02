using HelpDeskIA.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDeskIA.Datos.Configurations;

public sealed class EstadoTicketConfiguration : IEntityTypeConfiguration<EstadoTicket>
{
    public void Configure(EntityTypeBuilder<EstadoTicket> builder)
    {
        builder.Property(estado => estado.Nombre).HasMaxLength(450).IsRequired();
        builder.Property(estado => estado.FechaCreacion).HasDefaultValueSql("GETUTCDATE()");
        builder.Property(estado => estado.FechaActualizacion).HasDefaultValueSql("GETUTCDATE()");
        builder.HasIndex(estado => estado.Nombre).IsUnique();
    }
}
