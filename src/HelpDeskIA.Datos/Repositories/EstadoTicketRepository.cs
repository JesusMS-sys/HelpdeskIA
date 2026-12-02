using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA.Datos.Repositories;

public sealed class EstadoTicketRepository(HelpDeskIADbContext context) : IEstadoTicketRepository
{
    public async Task<IReadOnlyCollection<EstadoTicket>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.EstadosTicket
            .AsNoTracking()
            .OrderBy(estado => estado.Nombre)
            .ToListAsync(cancellationToken);
    }

    public Task<EstadoTicket?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context.EstadosTicket
            .AsNoTracking()
            .FirstOrDefaultAsync(estado => estado.Id == id, cancellationToken);
    }

    public Task<bool> ExistsByNameAsync(string nombre, int? excludedId = null, CancellationToken cancellationToken = default)
    {
        var query = context.EstadosTicket
            .AsNoTracking()
            .Where(estado => estado.Nombre == nombre);

        if (excludedId.HasValue)
        {
            query = query.Where(estado => estado.Id != excludedId.Value);
        }

        return query.AnyAsync(cancellationToken);
    }

    public Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default)
    {
        return context.Tickets
            .AsNoTracking()
            .AnyAsync(ticket => ticket.EstadoTicketId == id, cancellationToken);
    }

    public async Task<EstadoTicket> CreateAsync(EstadoTicket estado, CancellationToken cancellationToken = default)
    {
        context.EstadosTicket.Add(estado);
        await context.SaveChangesAsync(cancellationToken);
        return estado;
    }

    public async Task UpdateAsync(EstadoTicket estado, CancellationToken cancellationToken = default)
    {
        context.EstadosTicket.Update(estado);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(EstadoTicket estado, CancellationToken cancellationToken = default)
    {
        context.EstadosTicket.Remove(estado);
        await context.SaveChangesAsync(cancellationToken);
    }
}
