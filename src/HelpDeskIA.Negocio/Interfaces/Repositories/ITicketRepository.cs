using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Common;

namespace HelpDeskIA.Negocio.Interfaces.Repositories;

public interface ITicketRepository
{
    Task<PagedResult<Ticket>> GetByCreatorAsync(int creatorId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<PagedResult<Ticket>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Ticket?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Ticket?> GetOwnedByIdAsync(int id, int creatorId, CancellationToken cancellationToken = default);

    Task<bool> NumberExistsAsync(string number, CancellationToken cancellationToken = default);

    Task<Ticket> CreateAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task DeleteAsync(Ticket ticket, CancellationToken cancellationToken = default);
}
