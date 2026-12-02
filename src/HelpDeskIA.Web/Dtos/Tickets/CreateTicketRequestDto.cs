using System.ComponentModel.DataAnnotations;

namespace HelpDeskIA.Web.Dtos.Tickets;

public sealed class CreateTicketRequestDto
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(255, ErrorMessage = "El título no puede superar 255 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    public string Descripcion { get; set; } = string.Empty;

    public int? EstadoTicketId { get; set; }

    public int? PrioridadTicketId { get; set; }

    public DateTime? FechaVencimiento { get; set; }
}
