using System.ComponentModel.DataAnnotations;

namespace HelpDeskIA.Web.ViewModels.Tickets;

public sealed class CreateAdminTicketViewModel
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(255, ErrorMessage = "El título no puede superar 255 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = string.Empty;

    [Display(Name = "Estado")]
    public int? EstadoTicketId { get; set; }

    [Display(Name = "Prioridad")]
    public int? PrioridadTicketId { get; set; }

    [Display(Name = "Asignado")]
    public int? AsignadoId { get; set; }

    [Display(Name = "Fecha de vencimiento")]
    [DataType(DataType.Date)]
    public DateTime? FechaVencimiento { get; set; }
}
