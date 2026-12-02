using System.ComponentModel.DataAnnotations;

namespace HelpDeskIA.Web.ViewModels.Cuenta;

public sealed class ResetPasswordViewModel
{
    [Required]
    [EmailAddress]
    [StringLength(256)]
    [Display(Name = "Correo")]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Token { get; set; } = string.Empty;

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
