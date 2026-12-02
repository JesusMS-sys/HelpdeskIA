namespace HelpDeskIA.Web.ViewModels.Tickets;

public sealed class TicketViewModel
{
    public int Id { get; set; }

    public string Numero { get; set; } = string.Empty;

    public string Titulo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public string? Estado { get; set; }

    public string? Prioridad { get; set; }

    public string Creador { get; set; } = string.Empty;

    public string? Asignado { get; set; }

    public string? ResueltoPor { get; set; }

    public string? CerradoPor { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public DateTime? FechaResolucion { get; set; }

    public DateTime? FechaCierre { get; set; }

    public DateTime? FechaVencimiento { get; set; }
}
