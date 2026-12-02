using HelpDeskIA.Models;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class ErrorViewModelTests
{
    [Fact]
    public void ShowsRequestIdOnlyWhenAvailable()
    {
        var withoutRequestId = new ErrorViewModel();
        var withRequestId = new ErrorViewModel { RequestId = "abc-123" };

        Assert.False(withoutRequestId.ShowRequestId);
        Assert.True(withRequestId.ShowRequestId);
        Assert.Equal("abc-123", withRequestId.RequestId);
    }
}
