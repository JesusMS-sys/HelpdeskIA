namespace HelpDeskIA.Entidades;

public sealed class PrioridadTicket
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaActualizacion { get; set; }
}
