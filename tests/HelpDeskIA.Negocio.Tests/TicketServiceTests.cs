using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using HelpDeskIA.Negocio.Services;
using NSubstitute;
using Xunit;

namespace HelpDeskIA.Negocio.Tests;

public sealed class TicketServiceTests
{
    [Fact]
    public async Task CreateForUserSetsCreatorFromSessionArgument()
    {
        var repository = Substitute.For<ITicketRepository>();
        repository.NumberExistsAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(false);
        repository.CreateAsync(Arg.Any<Ticket>(), Arg.Any<CancellationToken>())
            .Returns(call => call.ArgAt<Ticket>(0));
        var service = new TicketService(repository, new TicketNumberGenerator());

        var result = await service.CreateForUserAsync(
            42,
            "No puedo iniciar sesión",
            "La pantalla no acepta mis credenciales.",
            TestContext.Current.CancellationToken);

        Assert.True(result.EsExito);
        Assert.Equal(42, result.Valor!.CreadorId);
        Assert.Matches("^T-\\d{8}-\\d{4}$", result.Valor.Numero);
    }

    [Fact]
    public async Task CreateForUserRetriesWhenGeneratedNumberAlreadyExists()
    {
        var repository = Substitute.For<ITicketRepository>();
        var firstCheck = true;
        repository.NumberExistsAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                if (firstCheck)
                {
                    firstCheck = false;
                    return true;
                }

                return false;
            });
        repository.CreateAsync(Arg.Any<Ticket>(), Arg.Any<CancellationToken>())
            .Returns(call => call.ArgAt<Ticket>(0));
        var service = new TicketService(repository, new TicketNumberGenerator());

        var result = await service.CreateForUserAsync(
            42,
            "Ticket válido",
            "Descripción válida",
            TestContext.Current.CancellationToken);

        Assert.True(result.EsExito);
        await repository.Received(2).NumberExistsAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("", "Descripción válida")]
    [InlineData("Título válido", "")]
    public async Task CreateForUserRejectsInvalidRequiredFields(string title, string description)
    {
        var repository = Substitute.For<ITicketRepository>();
        var service = new TicketService(repository, new TicketNumberGenerator());

        var result = await service.CreateForUserAsync(
            42,
            title,
            description,
            TestContext.Current.CancellationToken);

        Assert.False(result.EsExito);
    }

    [Fact]
    public async Task OwnedDetailRejectsTicketFromAnotherCreator()
    {
        var repository = Substitute.For<ITicketRepository>();
        repository.GetOwnedByIdAsync(9, 42, Arg.Any<CancellationToken>()).Returns((Ticket?)null);
        var service = new TicketService(repository, new TicketNumberGenerator());

        var result = await service.GetOwnedByIdAsync(9, 42, TestContext.Current.CancellationToken);

        Assert.False(result.EsExito);
        Assert.Equal("TICKET_NO_ENCONTRADO", result.CodigoError);
    }

    [Fact]
    public async Task UpdateKeepsCreatorAndNumber()
    {
        var ticket = new Ticket
        {
            Id = 5,
            Numero = "T-20261130-0001",
            CreadorId = 42,
            Titulo = "Anterior",
            Descripcion = "Anterior",
        };
        var repository = Substitute.For<ITicketRepository>();
        repository.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(ticket);
        var service = new TicketService(repository, new TicketNumberGenerator());

        var result = await service.UpdateAsync(
            5,
            "Nuevo título",
            "Nueva descripción",
            null,
            null,
            null,
            null,
            TestContext.Current.CancellationToken);

        Assert.True(result.EsExito);
        Assert.Equal("T-20261130-0001", ticket.Numero);
        Assert.Equal(42, ticket.CreadorId);
        Assert.NotNull(ticket.FechaActualizacion);
        await repository.Received(1).UpdateAsync(ticket, Arg.Any<CancellationToken>());
    }
}
