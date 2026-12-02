using HelpDeskIA.Datos;
using HelpDeskIA.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace HelpDeskIA.Datos.Tests;

public sealed class HelpDeskIADbContextModelTests
{
    [Fact]
    public void CatalogAndTicketKeysHaveUniqueIndexes()
    {
        using var context = CreateContext();
        var model = context.Model;

        AssertUniqueIndex(model, typeof(Ticket), "Numero");
        AssertUniqueIndex(model, typeof(EstadoTicket), "Nombre");
        AssertUniqueIndex(model, typeof(PrioridadTicket), "Nombre");
    }

    [Fact]
    public void CreationAndCatalogUpdateDatesUseUtcDefaults()
    {
        using var context = CreateContext();
        var model = context.Model;

        AssertUtcDefault(model, typeof(Usuario), "FechaCreacion");
        AssertUtcDefault(model, typeof(Usuario), "FechaActualizacion");
        AssertUtcDefault(model, typeof(Ticket), "FechaCreacion");
        AssertUtcDefault(model, typeof(EstadoTicket), "FechaCreacion");
        AssertUtcDefault(model, typeof(EstadoTicket), "FechaActualizacion");
        AssertUtcDefault(model, typeof(PrioridadTicket), "FechaCreacion");
        AssertUtcDefault(model, typeof(PrioridadTicket), "FechaActualizacion");

        var ticketUpdate = model.FindEntityType(typeof(Ticket))?.FindProperty("FechaActualizacion");
        Assert.NotNull(ticketUpdate);
        Assert.Null(ticketUpdate.GetDefaultValueSql());
    }

    [Fact]
    public void TicketRelationshipsUseRestrictedDeleteBehavior()
    {
        using var context = CreateContext();
        var ticket = context.Model.FindEntityType(typeof(Ticket));

        Assert.NotNull(ticket);

        var nombresEsperados = new[]
        {
            "Creador",
            "Asignado",
            "ResueltoPor",
            "CerradoPor",
            "EstadoTicket",
            "PrioridadTicket",
        };

        foreach (var nombre in nombresEsperados)
        {
            var foreignKey = ticket.GetForeignKeys().Single(relation => relation.DependentToPrincipal?.Name == nombre);
            Assert.Equal(DeleteBehavior.Restrict, foreignKey.DeleteBehavior);
        }

        Assert.Equal(6, ticket.GetForeignKeys().Count(relation => nombresEsperados.Contains(relation.DependentToPrincipal?.Name)));
    }

    private static HelpDeskIADbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<HelpDeskIADbContext>()
            .UseSqlServer("Server=localhost;Database=HelpDeskIA;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new HelpDeskIADbContext(options);
    }

    private static void AssertUniqueIndex(IModel model, Type entityType, string propertyName)
    {
        var entity = model.FindEntityType(entityType);
        Assert.NotNull(entity);

        var index = entity.GetIndexes().SingleOrDefault(candidate =>
            candidate.Properties.Count == 1 && candidate.Properties[0].Name == propertyName);

        Assert.NotNull(index);
        Assert.True(index.IsUnique);
    }

    private static void AssertUtcDefault(IModel model, Type entityType, string propertyName)
    {
        var entity = model.FindEntityType(entityType);
        Assert.NotNull(entity);

        var property = entity.FindProperty(propertyName);
        Assert.NotNull(property);
        Assert.Equal("GETUTCDATE()", property.GetDefaultValueSql(), ignoreCase: true);
    }
}
