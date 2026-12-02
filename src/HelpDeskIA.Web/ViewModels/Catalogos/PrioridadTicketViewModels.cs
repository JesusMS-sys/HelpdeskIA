using System.ComponentModel.DataAnnotations;

namespace HelpDeskIA.Web.ViewModels.Catalogos;

public sealed class PrioridadTicketViewModel
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaActualizacion { get; set; }
}

public sealed class PrioridadTicketInputViewModel
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(450, ErrorMessage = "El nombre no puede superar 450 caracteres.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;
}
