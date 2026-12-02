using HelpDeskIA.Web.Security;
using Microsoft.Extensions.Options;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class JwtConfigurationTests
{
    [Fact]
    public void ValidJwtConfigurationIsAccepted()
    {
        var validator = new JwtConfigurationValidator();
        var options = new JwtOptions
        {
            Issuer = "HelpDeskIA.Local",
            Audience = "HelpDeskIA.Api",
            SigningKey = "0123456789abcdef0123456789abcdef",
            ExpirationMinutes = 120,
        };

        var result = validator.Validate(Options.DefaultName, options);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void JwtRequiresExternallyConfiguredKeyAndFixedExpiration()
    {
        var validator = new JwtConfigurationValidator();

        var missingKey = validator.Validate(Options.DefaultName, new JwtOptions
        {
            Issuer = "HelpDeskIA.Local",
            Audience = "HelpDeskIA.Api",
            SigningKey = "",
            ExpirationMinutes = 120,
        });
        var wrongExpiration = validator.Validate(Options.DefaultName, new JwtOptions
        {
            Issuer = "HelpDeskIA.Local",
            Audience = "HelpDeskIA.Api",
            SigningKey = "0123456789abcdef0123456789abcdef",
            ExpirationMinutes = 60,
        });

        Assert.False(missingKey.Succeeded);
        Assert.False(wrongExpiration.Succeeded);
    }
}
