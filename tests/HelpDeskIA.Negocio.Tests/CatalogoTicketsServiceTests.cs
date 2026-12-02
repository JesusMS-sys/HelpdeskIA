using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using HelpDeskIA.Negocio.Services;
using NSubstitute;
using Xunit;

namespace HelpDeskIA.Negocio.Tests;

public sealed class CatalogoTicketsServiceTests
{
    [Fact]
    public async Task CreateEstadoRejectsDuplicateName()
    {
        var estadoRepository = Substitute.For<IEstadoTicketRepository>();
        var prioridadRepository = Substitute.For<IPrioridadTicketRepository>();
        estadoRepository.ExistsByNameAsync("Abierto", null, Arg.Any<CancellationToken>())
            .Returns(true);
        var service = new CatalogoTicketsService(estadoRepository, prioridadRepository);

        var result = await service.CreateEstadoAsync("Abierto", TestContext.Current.CancellationToken);

        Assert.False(result.EsExito);
        Assert.Equal("ESTADO_DUPLICADO", result.CodigoError);
    }

    [Fact]
    public async Task UpdateEstadoSetsUtcUpdateDate()
    {
        var estado = new EstadoTicket
        {
            Id = 7,
            Nombre = "Nuevo",
            FechaCreacion = DateTime.UtcNow.AddDays(-1),
        };
        var estadoRepository = Substitute.For<IEstadoTicketRepository>();
        var prioridadRepository = Substitute.For<IPrioridadTicketRepository>();
        estadoRepository.GetByIdAsync(7, Arg.Any<CancellationToken>()).Returns(estado);
        estadoRepository.ExistsByNameAsync("Cerrado", 7, Arg.Any<CancellationToken>()).Returns(false);
        var service = new CatalogoTicketsService(estadoRepository, prioridadRepository);

        var before = DateTime.UtcNow;
        var result = await service.UpdateEstadoAsync(7, "Cerrado", TestContext.Current.CancellationToken);

        Assert.True(result.EsExito);
        Assert.Equal("Cerrado", estado.Nombre);
        Assert.True(estado.FechaActualizacion >= before);
        await estadoRepository.Received(1).UpdateAsync(estado, Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("xxxxxxxxxxxxxxxxxxxx")]
    public async Task CreateEstadoRejectsEmptyWhitespaceOrDuplicateShortName(string nombre)
    {
        var estadoRepository = Substitute.For<IEstadoTicketRepository>();
        var prioridadRepository = Substitute.For<IPrioridadTicketRepository>();
        if (nombre.Length > 0)
        {
            estadoRepository.ExistsByNameAsync(nombre.Trim(), null, Arg.Any<CancellationToken>()).Returns(true);
        }
        var service = new CatalogoTicketsService(estadoRepository, prioridadRepository);

        var result = await service.CreateEstadoAsync(nombre, TestContext.Current.CancellationToken);

        Assert.False(result.EsExito);
        Assert.False(string.IsNullOrWhiteSpace(result.CodigoError));
    }

    [Fact]
    public async Task DeletePrioridadIsRejectedWhenInUse()
    {
        var prioridad = new PrioridadTicket { Id = 3, Nombre = "Alta" };
        var estadoRepository = Substitute.For<IEstadoTicketRepository>();
        var prioridadRepository = Substitute.For<IPrioridadTicketRepository>();
        prioridadRepository.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(prioridad);
        prioridadRepository.IsInUseAsync(3, Arg.Any<CancellationToken>()).Returns(true);
        var service = new CatalogoTicketsService(estadoRepository, prioridadRepository);

        var result = await service.DeletePrioridadAsync(3, TestContext.Current.CancellationToken);

        Assert.False(result.EsExito);
        Assert.Equal("PRIORIDAD_EN_USO", result.CodigoError);
        await prioridadRepository.DidNotReceive().DeleteAsync(Arg.Any<PrioridadTicket>(), Arg.Any<CancellationToken>());
    }
}
