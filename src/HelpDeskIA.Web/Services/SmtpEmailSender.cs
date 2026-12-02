using System.Net;
using System.Net.Mail;
using HelpDeskIA.Negocio.Interfaces.Services;
using Microsoft.Extensions.Options;

namespace HelpDeskIA.Web.Services;

public sealed class SmtpEmailSender(IOptions<SmtpOptions> options, ILogger<SmtpEmailSender> logger) : IEmailSender
{
    private readonly SmtpOptions _options = options.Value;

    public async Task SendPasswordResetAsync(string email, string resetUrl, CancellationToken cancellationToken = default)
    {
        ValidateConfiguration();

        using var message = new MailMessage
        {
            From = new MailAddress(_options.FromEmail, _options.FromName),
            Subject = "Restablecer contraseña de HelpDeskIA",
            Body = $"Para restablecer su contraseña, use este enlace: {resetUrl}",
            IsBodyHtml = false,
        };
        message.To.Add(email);

        using var smtpClient = new SmtpClient(_options.Host, _options.Port)
        {
            EnableSsl = _options.EnableSsl,
            Credentials = new NetworkCredential(_options.UserName, _options.Password),
        };

        await smtpClient.SendMailAsync(message, cancellationToken);
        logger.LogInformation("Correo de restablecimiento enviado");
    }

    private void ValidateConfiguration()
    {
        if (string.IsNullOrWhiteSpace(_options.Host)
            || string.IsNullOrWhiteSpace(_options.FromEmail)
            || string.IsNullOrWhiteSpace(_options.UserName)
            || string.IsNullOrWhiteSpace(_options.Password))
        {
            throw new InvalidOperationException("La configuración SMTP está incompleta.");
        }
    }
}
