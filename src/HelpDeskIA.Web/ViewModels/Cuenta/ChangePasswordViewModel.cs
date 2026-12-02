using System.ComponentModel.DataAnnotations;

namespace HelpDeskIA.Web.ViewModels.Cuenta;

public sealed class ChangePasswordViewModel
{
    [Required(ErrorMessage = "La contraseña nueva es obligatoria.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña nueva")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "La confirmación es obligatoria.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
    [Display(Name = "Confirmar contraseña")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
