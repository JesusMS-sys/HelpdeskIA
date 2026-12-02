using System.Reflection;
using HelpDeskIA.Web.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class TicketControllerAuthorizationTests
{
    [Fact]
    public void TicketControllerRequiresAuthentication()
    {
        var authorize = typeof(TicketsController).GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(authorize);
    }

    [Theory]
    [InlineData("Create")]
    [InlineData("Edit")]
    [InlineData("Delete")]
    [InlineData("AdminCreate")]
    public void TicketPostActionsRequireAntiforgery(string actionName)
    {
        var method = typeof(TicketsController)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public)
            .Where(candidate => candidate.Name == actionName)
            .Single(candidate => candidate.GetCustomAttribute<HttpPostAttribute>() != null);

        Assert.NotNull(method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
    }

    [Fact]
    public void AdministrativeIndexRequiresAdministratorRole()
    {
        var method = typeof(TicketsController).GetMethod(nameof(TicketsController.Index));

        Assert.NotNull(method);
        var authorize = method.GetCustomAttribute<AuthorizeAttribute>();
        Assert.NotNull(authorize);
        Assert.Equal("Administrador", authorize.Roles);
    }
}
