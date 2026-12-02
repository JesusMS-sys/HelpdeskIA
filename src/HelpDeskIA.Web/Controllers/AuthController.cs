using HelpDeskIA.Entidades;
using HelpDeskIA.Web.Dtos.Auth;
using HelpDeskIA.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskIA.Web.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public sealed class AuthController(
    UserManager<Usuario> userManager,
    SignInManager<Usuario> signInManager,
    JwtTokenService tokenService,
    ILogger<AuthController> logger) : ControllerBase
{
    [HttpPost("login")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType<LoginResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromForm] LoginRequestDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Unauthorized(new { message = "Credenciales inválidas." });
        }

        var usuario = await userManager.FindByEmailAsync(request.Email);
        if (usuario == null)
        {
            return Unauthorized(new { message = "Credenciales inválidas." });
        }

        var result = await signInManager.CheckPasswordSignInAsync(
            usuario,
            request.Password,
            lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            logger.LogWarning("Login REST rechazado para usuario {UsuarioId}", usuario.Id);
            return Unauthorized(new { message = "Credenciales inválidas." });
        }

        var roles = await userManager.GetRolesAsync(usuario);
        var (token, expiresAtUtc) = tokenService.CreateToken(usuario, roles);

        logger.LogInformation("Login REST emitió token para usuario {UsuarioId}", usuario.Id);
        return Ok(new LoginResponseDto(token, expiresAtUtc));
    }
}
