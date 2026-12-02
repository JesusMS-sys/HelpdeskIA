using HelpDeskIA.Entidades;
using Xunit;

namespace HelpDeskIA.Negocio.Tests;

public sealed class EntidadesSmokeTests
{
    [Fact]
    public void TicketCanBeCreatedWithOptionalRelationships()
    {
        var ticket = new Ticket
        {
            Numero = "T-20261130-0001",
            Titulo = "Incidencia de prueba",
            Descripcion = "Descripción determinista",
        };

        Assert.Equal("T-20261130-0001", ticket.Numero);
        Assert.Null(ticket.Creador);
        Assert.Null(ticket.EstadoTicket);
        Assert.Null(ticket.PrioridadTicket);
    }
}
