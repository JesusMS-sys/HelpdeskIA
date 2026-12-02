namespace HelpDeskIA.Entidades;

public sealed class Ticket
{
    public int Id { get; set; }

    public string Numero { get; set; } = string.Empty;

    public string Titulo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public int? EstadoTicketId { get; set; }

    public EstadoTicket? EstadoTicket { get; set; }

    public int? PrioridadTicketId { get; set; }

    public PrioridadTicket? PrioridadTicket { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public DateTime? FechaResolucion { get; set; }

    public DateTime? FechaCierre { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    public int? CreadorId { get; set; }

    public Usuario? Creador { get; set; }

    public int? AsignadoId { get; set; }

    public Usuario? Asignado { get; set; }

    public int? ResueltoPorId { get; set; }

    public Usuario? ResueltoPor { get; set; }

    public int? CerradoPorId { get; set; }

    public Usuario? CerradoPor { get; set; }
}
