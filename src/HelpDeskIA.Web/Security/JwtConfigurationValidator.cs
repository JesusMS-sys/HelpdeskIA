using Microsoft.Extensions.Options;

namespace HelpDeskIA.Web.Security;

public sealed class JwtConfigurationValidator : IValidateOptions<JwtOptions>
{
    public ValidateOptionsResult Validate(string? name, JwtOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Issuer))
        {
            return ValidateOptionsResult.Fail("Jwt:Issuer must be configured externally.");
        }

        if (string.IsNullOrWhiteSpace(options.Audience))
        {
            return ValidateOptionsResult.Fail("Jwt:Audience must be configured externally.");
        }

        if (string.IsNullOrWhiteSpace(options.SigningKey) || options.SigningKey.Length < 32)
        {
            return ValidateOptionsResult.Fail("Jwt:SigningKey must be configured externally with at least 32 characters.");
        }

        if (options.ExpirationMinutes != 120)
        {
            return ValidateOptionsResult.Fail("Jwt:ExpirationMinutes must be 120.");
        }

        return ValidateOptionsResult.Success;
    }
}
