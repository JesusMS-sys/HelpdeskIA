using HelpDeskIA.Entidades;

namespace HelpDeskIA.Negocio.Interfaces.Repositories;

public interface IPrioridadTicketRepository
{
    Task<IReadOnlyCollection<PrioridadTicket>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<PrioridadTicket?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(string nombre, int? excludedId = null, CancellationToken cancellationToken = default);

    Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default);

    Task<PrioridadTicket> CreateAsync(PrioridadTicket prioridad, CancellationToken cancellationToken = default);

    Task UpdateAsync(PrioridadTicket prioridad, CancellationToken cancellationToken = default);

    Task DeleteAsync(PrioridadTicket prioridad, CancellationToken cancellationToken = default);
}
