using System.ComponentModel.DataAnnotations;

namespace HelpDeskIA.Web.ViewModels.Cuenta;

public sealed class VerifyEmailViewModel
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
    [StringLength(256)]
    [Display(Name = "Correo")]
    public string Email { get; set; } = string.Empty;
}
