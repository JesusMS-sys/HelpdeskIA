using HelpDeskIA.Negocio.Interfaces.Services;
using HelpDeskIA.Web.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class SmtpConfigurationTests
{
    [Fact]
    public async Task SmtpSenderRejectsIncompleteConfiguration()
    {
        var sender = new SmtpEmailSender(
            Options.Create(new SmtpOptions()),
            NullLogger<SmtpEmailSender>.Instance);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            sender.SendPasswordResetAsync(
                "usuario@ejemplo.com",
                "https://example.com/reset",
                TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task DevelopmentSenderDoesNotWriteEmail()
    {
        IEmailSender sender = new DevelopmentEmailSender(NullLogger<DevelopmentEmailSender>.Instance);

        var exception = await Record.ExceptionAsync(() => sender.SendPasswordResetAsync(
            "usuario@ejemplo.com",
            "https://example.com/reset",
            TestContext.Current.CancellationToken));

        Assert.Null(exception);
    }
}
