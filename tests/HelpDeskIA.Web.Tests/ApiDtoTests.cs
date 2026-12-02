using HelpDeskIA.Web.Dtos.Auth;
using HelpDeskIA.Web.Dtos.Tickets;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class ApiDtoTests
{
    [Fact]
    public void LoginRequestDoesNotExposeInternalIdentityProperties()
    {
        var type = typeof(LoginRequestDto);

        Assert.Equal(2, type.GetProperties().Length);
        Assert.NotNull(type.GetProperty("Email"));
        Assert.NotNull(type.GetProperty("Password"));
    }

    [Fact]
    public void CreateTicketRequestDoesNotExposeCreatorOrNumber()
    {
        var type = typeof(CreateTicketRequestDto);

        Assert.Null(type.GetProperty("CreadorId"));
        Assert.Null(type.GetProperty("Numero"));
        Assert.NotNull(type.GetProperty("EstadoTicketId"));
        Assert.NotNull(type.GetProperty("PrioridadTicketId"));
    }

    [Fact]
    public void TicketResponseContainsOnlySafeRepresentation()
    {
        var dto = new TicketResponseDto(
            1,
            "T-20261130-0001",
            "Título",
            "Descripción",
            2,
            "Abierto",
            3,
            "Alta",
            DateTime.UtcNow,
            null);

        Assert.Equal(1, dto.Id);
        Assert.Equal("Abierto", dto.EstadoTicketNombre);
        Assert.Equal("Alta", dto.PrioridadTicketNombre);
    }
}
