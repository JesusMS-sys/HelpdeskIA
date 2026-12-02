using System.ComponentModel.DataAnnotations;

namespace HelpDeskIA.Web.ViewModels.Tickets;

public sealed class CreateUserTicketViewModel
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(255, ErrorMessage = "El título no puede superar 255 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = string.Empty;
}
