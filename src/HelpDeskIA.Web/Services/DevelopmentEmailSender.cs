using HelpDeskIA.Negocio.Interfaces.Services;

namespace HelpDeskIA.Web.Services;

public sealed class DevelopmentEmailSender(ILogger<DevelopmentEmailSender> logger) : IEmailSender
{
    public Task SendPasswordResetAsync(string email, string resetUrl, CancellationToken cancellationToken = default)
    {
        logger.LogWarning("Correo SMTP omitido en desarrollo para {Email}", email);
        return Task.CompletedTask;
    }
}
