using HelpDeskIA.Web.ViewModels.Tickets;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class TicketViewModelTests
{
    [Fact]
    public void UserInputDoesNotExposeCreatorOrNumber()
    {
        var modelType = typeof(CreateUserTicketViewModel);

        Assert.Null(modelType.GetProperty("CreadorId"));
        Assert.Null(modelType.GetProperty("Numero"));
    }

    [Fact]
    public void AdminInputHasCatalogAssignmentAndDueDateOnly()
    {
        var modelType = typeof(CreateAdminTicketViewModel);

        Assert.NotNull(modelType.GetProperty("EstadoTicketId"));
        Assert.NotNull(modelType.GetProperty("PrioridadTicketId"));
        Assert.NotNull(modelType.GetProperty("AsignadoId"));
        Assert.NotNull(modelType.GetProperty("FechaVencimiento"));
        Assert.Null(modelType.GetProperty("CreadorId"));
        Assert.Null(modelType.GetProperty("Numero"));
    }
}
