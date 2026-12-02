using HelpDeskIA.Negocio.Common;
using Xunit;

namespace HelpDeskIA.Negocio.Tests;

public sealed class TicketNumberGeneratorTests
{
    [Fact]
    public void GeneratesReadableUniqueShapedNumber()
    {
        var generator = new TicketNumberGenerator();

        var first = generator.Generate(new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc));
        var second = generator.Generate(new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc));

        Assert.Matches("^T-20261130-\\d{4}$", first);
        Assert.Matches("^T-20261130-\\d{4}$", second);
    }
}
