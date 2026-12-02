using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.SqlClient;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using HelpDeskIA.Datos.Repositories;

namespace HelpDeskIA.Datos;

public static class DependencyInjection
{
    private const string DatabaseName = "HelpDeskIA";
    private const int SqlServerCompatibilityLevel = 160;

    public static IServiceCollection AddDatos(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Configure ConnectionStrings:DefaultConnection externally for the HelpDeskIA database.");
        }

        var connectionDetails = new SqlConnectionStringBuilder(connectionString);
        if (!string.Equals(connectionDetails.InitialCatalog, DatabaseName, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection must target the HelpDeskIA database.");
        }

        services.AddDbContext<HelpDeskIADbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
                sqlOptions.UseCompatibilityLevel(SqlServerCompatibilityLevel)));
        services.AddDataProtection()
            .SetApplicationName(DatabaseName)
            .PersistKeysToDbContext<HelpDeskIADbContext>();

        services.AddScoped<IEstadoTicketRepository, EstadoTicketRepository>();
        services.AddScoped<IPrioridadTicketRepository, PrioridadTicketRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();

        return services;
    }
}
