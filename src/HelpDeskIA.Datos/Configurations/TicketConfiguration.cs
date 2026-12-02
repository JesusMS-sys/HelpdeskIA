using HelpDeskIA.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDeskIA.Datos.Configurations;

public sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.Property(ticket => ticket.Numero).HasMaxLength(20).IsRequired();
        builder.Property(ticket => ticket.Titulo).HasMaxLength(255).IsRequired();
        builder.Property(ticket => ticket.Descripcion).IsRequired();
        builder.Property(ticket => ticket.FechaCreacion).HasDefaultValueSql("GETUTCDATE()");
        builder.HasIndex(ticket => ticket.Numero).IsUnique();

        builder.HasOne(ticket => ticket.Creador).WithMany().HasForeignKey(ticket => ticket.CreadorId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(ticket => ticket.Asignado).WithMany().HasForeignKey(ticket => ticket.AsignadoId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(ticket => ticket.ResueltoPor).WithMany().HasForeignKey(ticket => ticket.ResueltoPorId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(ticket => ticket.CerradoPor).WithMany().HasForeignKey(ticket => ticket.CerradoPorId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(ticket => ticket.EstadoTicket).WithMany().HasForeignKey(ticket => ticket.EstadoTicketId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(ticket => ticket.PrioridadTicket).WithMany().HasForeignKey(ticket => ticket.PrioridadTicketId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
    }
}
