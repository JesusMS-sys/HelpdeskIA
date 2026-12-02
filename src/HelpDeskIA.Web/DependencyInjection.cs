using HelpDeskIA.Negocio.Interfaces.Services;
using HelpDeskIA.Web.Services;

namespace HelpDeskIA.Web;

public static class DependencyInjection
{
    public static IServiceCollection AddEmailSender(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SectionName));

        if (environment.IsDevelopment())
        {
            services.AddScoped<IEmailSender, DevelopmentEmailSender>();
        }
        else
        {
            services.AddScoped<IEmailSender, SmtpEmailSender>();
        }

        services.AddSingleton<JwtTokenService>();

        return services;
    }
}
