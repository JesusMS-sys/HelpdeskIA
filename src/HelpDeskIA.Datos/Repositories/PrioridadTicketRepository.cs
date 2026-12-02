using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA.Datos.Repositories;

public sealed class PrioridadTicketRepository(HelpDeskIADbContext context) : IPrioridadTicketRepository
{
    public async Task<IReadOnlyCollection<PrioridadTicket>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.PrioridadesTicket
            .AsNoTracking()
            .OrderBy(prioridad => prioridad.Nombre)
            .ToListAsync(cancellationToken);
    }

    public Task<PrioridadTicket?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context.PrioridadesTicket
            .AsNoTracking()
            .FirstOrDefaultAsync(prioridad => prioridad.Id == id, cancellationToken);
    }

    public Task<bool> ExistsByNameAsync(string nombre, int? excludedId = null, CancellationToken cancellationToken = default)
    {
        var query = context.PrioridadesTicket
            .AsNoTracking()
            .Where(prioridad => prioridad.Nombre == nombre);

        if (excludedId.HasValue)
        {
            query = query.Where(prioridad => prioridad.Id != excludedId.Value);
        }

        return query.AnyAsync(cancellationToken);
    }

    public Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default)
    {
        return context.Tickets
            .AsNoTracking()
            .AnyAsync(ticket => ticket.PrioridadTicketId == id, cancellationToken);
    }

    public async Task<PrioridadTicket> CreateAsync(PrioridadTicket prioridad, CancellationToken cancellationToken = default)
    {
        context.PrioridadesTicket.Add(prioridad);
        await context.SaveChangesAsync(cancellationToken);
        return prioridad;
    }

    public async Task UpdateAsync(PrioridadTicket prioridad, CancellationToken cancellationToken = default)
    {
        context.PrioridadesTicket.Update(prioridad);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(PrioridadTicket prioridad, CancellationToken cancellationToken = default)
    {
        context.PrioridadesTicket.Remove(prioridad);
        await context.SaveChangesAsync(cancellationToken);
    }
}
