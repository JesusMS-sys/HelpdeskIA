using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Interfaces.Services;
using HelpDeskIA.Web.ViewModels.Cuenta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskIA.Web.Controllers;

public sealed class CuentaController(
    UserManager<Usuario> userManager,
    SignInManager<Usuario> signInManager,
    IEmailSender emailSender,
    ILogger<CuentaController> logger) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        var model = new LoginViewModel { ReturnUrl = returnUrl };
        return View(model);
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usuario = await userManager.FindByEmailAsync(model.Email);
        if (usuario == null)
        {
            ModelState.AddModelError(string.Empty, "Correo o contraseña inválidos.");
            return View(model);
        }

        var resultado = await signInManager.PasswordSignInAsync(
            usuario,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (resultado.Succeeded)
        {
            logger.LogInformation("Inicio de sesión de usuario {UsuarioId}", usuario.Id);
            return RedirectToLocal(model.ReturnUrl);
        }

        if (resultado.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "La cuenta está bloqueada temporalmente. Intente nuevamente más tarde.");
            return View(model);
        }

        ModelState.AddModelError(string.Empty, "Correo o contraseña inválidos.");
        return View(model);
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usuario = new Usuario
        {
            NombreCompleto = model.NombreCompleto,
            UserName = model.Email,
            Email = model.Email,
        };

        var resultado = await userManager.CreateAsync(usuario, model.Password);
        if (!resultado.Succeeded)
        {
            AddIdentityErrors(resultado);
            return View(model);
        }

        var resultadoRol = await userManager.AddToRoleAsync(usuario, "Usuario");
        if (!resultadoRol.Succeeded)
        {
            await userManager.DeleteAsync(usuario);
            ModelState.AddModelError(string.Empty, "El registro no pudo completarse porque el rol Usuario no está disponible.");
            return View(model);
        }

        await signInManager.SignInAsync(usuario, isPersistent: false);
        logger.LogInformation("Usuario {UsuarioId} registrado", usuario.Id);
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult VerifyEmail()
    {
        return View(new VerifyEmailViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usuario = await userManager.FindByEmailAsync(model.Email);
        if (usuario != null)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(usuario);
            var ruta = Url.Action(
                nameof(ResetPassword),
                "Cuenta",
                new { email = usuario.Email, token },
                Request.Scheme,
                Request.Host.Value);

            if (!string.IsNullOrWhiteSpace(ruta))
            {
                await emailSender.SendPasswordResetAsync(usuario.Email!, ruta, HttpContext.RequestAborted);
            }

            logger.LogInformation("Solicitud de restablecimiento procesada para usuario {UsuarioId}", usuario.Id);
        }

        return RedirectToAction(nameof(ResetPasswordConfirmation));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ResetPassword(string email, string token)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
        {
            return RedirectToAction(nameof(ResetPasswordConfirmation));
        }

        return View(new ResetPasswordViewModel
        {
            Email = email,
            Token = token,
        });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usuario = await userManager.FindByEmailAsync(model.Email);
        if (usuario == null)
        {
            return RedirectToAction(nameof(ResetPasswordConfirmation));
        }

        var resultado = await userManager.ResetPasswordAsync(usuario, model.Token, model.Password);
        if (resultado.Succeeded)
        {
            logger.LogInformation("Contraseña restablecida para usuario {UsuarioId}", usuario.Id);
            return RedirectToAction(nameof(ResetPasswordConfirmation));
        }

        AddIdentityErrors(resultado);
        return View(model);
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ResetPasswordConfirmation()
    {
        return View();
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usuario = await userManager.GetUserAsync(User);
        if (usuario == null)
        {
            return Challenge();
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(usuario);
        var resultado = await userManager.ResetPasswordAsync(usuario, token, model.Password);
        if (resultado.Succeeded)
        {
            logger.LogInformation("Contraseña cambiada para usuario {UsuarioId}", usuario.Id);
            await signInManager.RefreshSignInAsync(usuario);
            return RedirectToAction("Index", "Home");
        }

        AddIdentityErrors(resultado);
        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    private void AddIdentityErrors(IdentityResult resultado)
    {
        foreach (var error in resultado.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
