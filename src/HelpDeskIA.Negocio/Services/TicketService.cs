using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using HelpDeskIA.Negocio.Interfaces.Services;

namespace HelpDeskIA.Negocio.Services;

public sealed class TicketService(ITicketRepository repository, TicketNumberGenerator numberGenerator) : ITicketService
{
    private const int MaxTicketNumberAttempts = 10;

    public Task<PagedResult<Ticket>> GetMyTicketsAsync(int creatorId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return repository.GetByCreatorAsync(creatorId, NormalizePage(pageNumber), NormalizeSize(pageSize), cancellationToken);
    }

    public Task<PagedResult<Ticket>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return repository.GetAllAsync(NormalizePage(pageNumber), NormalizeSize(pageSize), cancellationToken);
    }

    public async Task<Result<Ticket>> GetOwnedByIdAsync(int id, int creatorId, CancellationToken cancellationToken = default)
    {
        var ticket = await repository.GetOwnedByIdAsync(id, creatorId, cancellationToken);
        return ticket == null
            ? Result<Ticket>.Fallo("TICKET_NO_ENCONTRADO", "El ticket no existe o no pertenece al usuario.")
            : Result<Ticket>.Exito(ticket);
    }

    public async Task<Result<Ticket>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var ticket = await repository.GetByIdAsync(id, cancellationToken);
        return ticket == null
            ? Result<Ticket>.Fallo("TICKET_NO_ENCONTRADO", "El ticket no existe.")
            : Result<Ticket>.Exito(ticket);
    }

    public async Task<Result<Ticket>> CreateForUserAsync(int creatorId, string title, string description, CancellationToken cancellationToken = default)
    {
        var validation = ValidateTicket(title, description);
        if (!validation.EsExito)
        {
            return Result<Ticket>.Fallo(validation.CodigoError!, validation.Mensaje!);
        }

        return await CreateAsync(creatorId, title.Trim(), description.Trim(), null, null, null, null, cancellationToken);
    }

    public async Task<Result<Ticket>> CreateForAdminAsync(int creatorId, string title, string description, int? statusId, int? priorityId, int? assignedId, DateTime? dueDate, CancellationToken cancellationToken = default)
    {
        var validation = ValidateTicket(title, description);
        if (!validation.EsExito)
        {
            return Result<Ticket>.Fallo(validation.CodigoError!, validation.Mensaje!);
        }

        return await CreateAsync(creatorId, title.Trim(), description.Trim(), statusId, priorityId, assignedId, dueDate, cancellationToken);
    }

    public async Task<Result> UpdateAsync(int id, string title, string description, int? statusId, int? priorityId, int? assignedId, DateTime? dueDate, CancellationToken cancellationToken = default)
    {
        var validation = ValidateTicket(title, description);
        if (!validation.EsExito)
        {
            return validation;
        }

        var ticket = await repository.GetByIdAsync(id, cancellationToken);
        if (ticket == null)
        {
            return Result.Fallo("TICKET_NO_ENCONTRADO", "El ticket no existe.");
        }

        ticket.Titulo = title.Trim();
        ticket.Descripcion = description.Trim();
        ticket.EstadoTicketId = statusId;
        ticket.PrioridadTicketId = priorityId;
        ticket.AsignadoId = assignedId;
        ticket.FechaVencimiento = dueDate;
        ticket.FechaActualizacion = DateTime.UtcNow;

        await repository.UpdateAsync(ticket, cancellationToken);
        return Result.Exito();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var ticket = await repository.GetByIdAsync(id, cancellationToken);
        if (ticket == null)
        {
            return Result.Fallo("TICKET_NO_ENCONTRADO", "El ticket no existe.");
        }

        await repository.DeleteAsync(ticket, cancellationToken);
        return Result.Exito();
    }

    private async Task<Result<Ticket>> CreateAsync(int creatorId, string title, string description, int? statusId, int? priorityId, int? assignedId, DateTime? dueDate, CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < MaxTicketNumberAttempts; attempt++)
        {
            var number = numberGenerator.Generate(DateTime.UtcNow);
            if (await repository.NumberExistsAsync(number, cancellationToken))
            {
                continue;
            }

            var ticket = new Ticket
            {
                Numero = number,
                Titulo = title,
                Descripcion = description,
                EstadoTicketId = statusId,
                PrioridadTicketId = priorityId,
                AsignadoId = assignedId,
                FechaVencimiento = dueDate,
                CreadorId = creatorId,
                FechaCreacion = DateTime.UtcNow,
            };

            var created = await repository.CreateAsync(ticket, cancellationToken);
            return Result<Ticket>.Exito(created);
        }

        return Result<Ticket>.Fallo("NUMERO_NO_GENERADO", "No fue posible generar un número único para el ticket.");
    }

    private static Result ValidateTicket(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 255)
        {
            return Result.Fallo("TITULO_INVALIDO", "El título es obligatorio y no puede superar 255 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            return Result.Fallo("DESCRIPCION_INVALIDA", "La descripción es obligatoria.");
        }

        return Result.Exito();
    }

    private static int NormalizePage(int pageNumber) => pageNumber < 1 ? 1 : pageNumber;

    private static int NormalizeSize(int pageSize)
    {
        return pageSize is < 1 or > 100 ? 10 : pageSize;
    }
}
