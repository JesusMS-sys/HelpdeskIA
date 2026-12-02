namespace HelpDeskIA.Web.Dtos.Tickets;

public sealed record TicketResponseDto(
    int Id,
    string Numero,
    string Titulo,
    string Descripcion,
    int? EstadoTicketId,
    string? EstadoTicketNombre,
    int? PrioridadTicketId,
    string? PrioridadTicketNombre,
    DateTime FechaCreacion,
    DateTime? FechaVencimiento);
