using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Services;
using HelpDeskIA.Negocio.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDeskIA.Negocio;

public static class DependencyInjection
{
    public static IServiceCollection AddNegocio(this IServiceCollection services)
    {
        services.AddScoped<ICatalogoTicketsService, CatalogoTicketsService>();
        services.AddSingleton<TicketNumberGenerator>();
        services.AddScoped<ITicketService, TicketService>();
        return services;
    }
}
