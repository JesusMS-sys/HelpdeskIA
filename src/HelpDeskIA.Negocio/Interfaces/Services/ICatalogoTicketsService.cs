using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Common;

namespace HelpDeskIA.Negocio.Interfaces.Services;

public interface ICatalogoTicketsService
{
    Task<IReadOnlyCollection<EstadoTicket>> GetEstadosAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<PrioridadTicket>> GetPrioridadesAsync(CancellationToken cancellationToken = default);

    Task<Result<EstadoTicket>> GetEstadoByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<PrioridadTicket>> GetPrioridadByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<EstadoTicket>> CreateEstadoAsync(string nombre, CancellationToken cancellationToken = default);

    Task<Result<PrioridadTicket>> CreatePrioridadAsync(string nombre, CancellationToken cancellationToken = default);

    Task<Result> UpdateEstadoAsync(int id, string nombre, CancellationToken cancellationToken = default);

    Task<Result> UpdatePrioridadAsync(int id, string nombre, CancellationToken cancellationToken = default);

    Task<Result> DeleteEstadoAsync(int id, CancellationToken cancellationToken = default);

    Task<Result> DeletePrioridadAsync(int id, CancellationToken cancellationToken = default);
}
