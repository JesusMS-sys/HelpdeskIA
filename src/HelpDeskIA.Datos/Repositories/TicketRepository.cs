using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA.Datos.Repositories;

public sealed class TicketRepository(HelpDeskIADbContext context) : ITicketRepository
{
    public Task<PagedResult<Ticket>> GetByCreatorAsync(int creatorId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Tickets
            .AsNoTracking()
            .Where(ticket => ticket.CreadorId == creatorId);

        return GetPagedAsync(query, pageNumber, pageSize, cancellationToken);
    }

    public Task<PagedResult<Ticket>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Tickets.AsNoTracking();
        return GetPagedAsync(query, pageNumber, pageSize, cancellationToken);
    }

    public Task<Ticket?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return GetDetailsQuery()
            .FirstOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);
    }

    public Task<Ticket?> GetOwnedByIdAsync(int id, int creatorId, CancellationToken cancellationToken = default)
    {
        return GetDetailsQuery()
            .FirstOrDefaultAsync(ticket => ticket.Id == id && ticket.CreadorId == creatorId, cancellationToken);
    }

    public Task<bool> NumberExistsAsync(string number, CancellationToken cancellationToken = default)
    {
        return context.Tickets
            .AsNoTracking()
            .AnyAsync(ticket => ticket.Numero == number, cancellationToken);
    }

    public async Task<Ticket> CreateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        context.Tickets.Add(ticket);
        await context.SaveChangesAsync(cancellationToken);
        return ticket;
    }

    public async Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        var trackedTicket = await context.Tickets
            .FirstAsync(existing => existing.Id == ticket.Id, cancellationToken);

        trackedTicket.Titulo = ticket.Titulo;
        trackedTicket.Descripcion = ticket.Descripcion;
        trackedTicket.EstadoTicketId = ticket.EstadoTicketId;
        trackedTicket.PrioridadTicketId = ticket.PrioridadTicketId;
        trackedTicket.AsignadoId = ticket.AsignadoId;
        trackedTicket.FechaVencimiento = ticket.FechaVencimiento;
        trackedTicket.FechaActualizacion = ticket.FechaActualizacion ?? DateTime.UtcNow;

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        var trackedTicket = await context.Tickets
            .FirstOrDefaultAsync(existing => existing.Id == ticket.Id, cancellationToken);

        if (trackedTicket == null)
        {
            return;
        }

        context.Tickets.Remove(trackedTicket);
        await context.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<Ticket> GetDetailsQuery()
    {
        return context.Tickets
            .AsNoTracking()
            .Include(ticket => ticket.EstadoTicket)
            .Include(ticket => ticket.PrioridadTicket)
            .Include(ticket => ticket.Creador)
            .Include(ticket => ticket.Asignado)
            .Include(ticket => ticket.ResueltoPor)
            .Include(ticket => ticket.CerradoPor);
    }

    private async Task<PagedResult<Ticket>> GetPagedAsync(IQueryable<Ticket> query, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Include(ticket => ticket.EstadoTicket)
            .Include(ticket => ticket.PrioridadTicket)
            .Include(ticket => ticket.Creador)
            .Include(ticket => ticket.Asignado)
            .OrderByDescending(ticket => ticket.FechaCreacion)
            .ThenByDescending(ticket => ticket.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Ticket>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
        };
    }
}
