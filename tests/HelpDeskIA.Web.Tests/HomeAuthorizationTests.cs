using System.Reflection;
using HelpDeskIA.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class HomeAuthorizationTests
{
    [Fact]
    public void IndexAndErrorAreAnonymous()
    {
        AssertAllowAnonymous(nameof(HomeController.Index));
        AssertAllowAnonymous(nameof(HomeController.Error));
    }

    [Fact]
    public void PrivacyRequiresAuthentication()
    {
        var method = typeof(HomeController).GetMethod(nameof(HomeController.Privacy));

        Assert.NotNull(method);
        Assert.NotNull(method.GetCustomAttribute<AuthorizeAttribute>());
    }

    [Theory]
    [InlineData(nameof(HomeController.Admin), "Administrador")]
    [InlineData(nameof(HomeController.AreaUsuario), "Usuario")]
    public void RolePagesRequireExpectedRole(string actionName, string roleName)
    {
        var method = typeof(HomeController).GetMethod(actionName);

        Assert.NotNull(method);
        var authorize = method.GetCustomAttribute<AuthorizeAttribute>();
        Assert.NotNull(authorize);
        Assert.Equal(roleName, authorize.Roles);
    }

    private static void AssertAllowAnonymous(string actionName)
    {
        var method = typeof(HomeController).GetMethod(actionName);

        Assert.NotNull(method);
        Assert.NotNull(method.GetCustomAttribute<AllowAnonymousAttribute>());
    }
}
