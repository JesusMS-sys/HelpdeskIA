using HelpDeskIA.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDeskIA.Datos.Configurations;

public sealed class PrioridadTicketConfiguration : IEntityTypeConfiguration<PrioridadTicket>
{
    public void Configure(EntityTypeBuilder<PrioridadTicket> builder)
    {
        builder.Property(prioridad => prioridad.Nombre).HasMaxLength(450).IsRequired();
        builder.Property(prioridad => prioridad.FechaCreacion).HasDefaultValueSql("GETUTCDATE()");
        builder.Property(prioridad => prioridad.FechaActualizacion).HasDefaultValueSql("GETUTCDATE()");
        builder.HasIndex(prioridad => prioridad.Nombre).IsUnique();
    }
}
