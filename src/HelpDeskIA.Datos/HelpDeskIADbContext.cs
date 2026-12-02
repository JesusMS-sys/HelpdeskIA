using HelpDeskIA.Entidades;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA.Datos;

public sealed class HelpDeskIADbContext(DbContextOptions<HelpDeskIADbContext> options)
    : IdentityDbContext<Usuario, Rol, int>(options), IDataProtectionKeyContext
{
    public DbSet<Ticket> Tickets => Set<Ticket>();

    public DbSet<EstadoTicket> EstadosTicket => Set<EstadoTicket>();

    public DbSet<PrioridadTicket> PrioridadesTicket => Set<PrioridadTicket>();

    public DbSet<DataProtectionKey> DataProtectionKeys { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(HelpDeskIADbContext).Assembly);
    }
}
