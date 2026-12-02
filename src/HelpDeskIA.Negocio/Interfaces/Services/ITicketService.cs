using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Common;

namespace HelpDeskIA.Negocio.Interfaces.Services;

public interface ITicketService
{
    Task<PagedResult<Ticket>> GetMyTicketsAsync(int creatorId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<PagedResult<Ticket>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<Ticket>> GetOwnedByIdAsync(int id, int creatorId, CancellationToken cancellationToken = default);

    Task<Result<Ticket>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<Ticket>> CreateForUserAsync(int creatorId, string title, string description, CancellationToken cancellationToken = default);

    Task<Result<Ticket>> CreateForAdminAsync(int creatorId, string title, string description, int? statusId, int? priorityId, int? assignedId, DateTime? dueDate, CancellationToken cancellationToken = default);

    Task<Result> UpdateAsync(int id, string title, string description, int? statusId, int? priorityId, int? assignedId, DateTime? dueDate, CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
