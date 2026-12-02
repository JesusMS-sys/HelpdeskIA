using HelpDeskIA.Web.Commands;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class SeedCommandTests
{
    [Theory]
    [InlineData("seed:roles")]
    [InlineData("seed:admin")]
    [InlineData("SEED:ROLES")]
    public void RecognizesSeedCommands(string command)
    {
        Assert.True(CommandLineCommand.IsSeedCommand(new[] { command }));
    }

    [Fact]
    public void DoesNotRecognizeNormalArguments()
    {
        Assert.False(CommandLineCommand.IsSeedCommand(Array.Empty<string>()));
        Assert.False(CommandLineCommand.IsSeedCommand(new[] { "run" }));
    }
}
