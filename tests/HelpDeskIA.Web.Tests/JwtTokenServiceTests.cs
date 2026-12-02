using HelpDeskIA.Entidades;
using HelpDeskIA.Web.Security;
using HelpDeskIA.Web.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class JwtTokenServiceTests
{
    [Fact]
    public void CreatesTokenWithUserNameEmailAndRoles()
    {
        var service = new JwtTokenService(Options.Create(new JwtOptions
        {
            Issuer = "HelpDeskIA.Test",
            Audience = "HelpDeskIA.Api",
            SigningKey = "0123456789abcdef0123456789abcdef",
            ExpirationMinutes = 120,
        }));
        var usuario = new Usuario
        {
            Id = 42,
            Email = "usuario@ejemplo.com",
            NombreCompleto = "Usuario Prueba",
        };

        var (token, expiresAtUtc) = service.CreateToken(usuario, new[] { "Usuario" });
        var parsed = new JsonWebToken(token);

        Assert.Contains(parsed.Claims, claim => claim.Type == JwtRegisteredClaimNames.Sub && claim.Value == "42");
        Assert.Contains(parsed.Claims, claim => claim.Type == JwtRegisteredClaimNames.Email && claim.Value == "usuario@ejemplo.com");
        Assert.True(expiresAtUtc > DateTime.UtcNow.AddMinutes(119));
    }
}
