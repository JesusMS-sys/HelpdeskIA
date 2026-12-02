using Microsoft.AspNetCore.Identity;

namespace HelpDeskIA.Entidades;

public sealed class Usuario : IdentityUser<int>
{
    public string NombreCompleto { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaActualizacion { get; set; }
}
