using HelpDeskIA.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class HomeControllerTests
{
    [Fact]
    public void IndexReturnsView()
    {
        var controller = new HomeController();

        var resultado = controller.Index();

        Assert.IsType<ViewResult>(resultado);
    }
}
