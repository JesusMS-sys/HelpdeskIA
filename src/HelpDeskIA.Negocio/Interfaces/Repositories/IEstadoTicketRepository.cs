using HelpDeskIA.Entidades;

namespace HelpDeskIA.Negocio.Interfaces.Repositories;

public interface IEstadoTicketRepository
{
    Task<IReadOnlyCollection<EstadoTicket>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<EstadoTicket?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(string nombre, int? excludedId = null, CancellationToken cancellationToken = default);

    Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default);

    Task<EstadoTicket> CreateAsync(EstadoTicket estado, CancellationToken cancellationToken = default);

    Task UpdateAsync(EstadoTicket estado, CancellationToken cancellationToken = default);

    Task DeleteAsync(EstadoTicket estado, CancellationToken cancellationToken = default);
}
