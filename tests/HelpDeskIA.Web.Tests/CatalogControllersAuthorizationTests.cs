using System.Reflection;
using HelpDeskIA.Web.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class CatalogControllersAuthorizationTests
{
    [Theory]
    [InlineData(typeof(EstadosTicketController))]
    [InlineData(typeof(PrioridadesTicketController))]
    public void CatalogControllerRequiresAdministrator(Type controllerType)
    {
        var classAuthorize = controllerType.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(classAuthorize);
        Assert.Equal("Administrador", classAuthorize.Roles);
    }

    [Theory]
    [InlineData(typeof(EstadosTicketController))]
    [InlineData(typeof(PrioridadesTicketController))]
    public void CatalogCreateAndEditPostsRequireAntiforgery(Type controllerType)
    {
        foreach (var actionName in new[] { "Create", "Edit", "Delete" })
        {
            var method = controllerType
                .GetMethods(BindingFlags.Instance | BindingFlags.Public)
                .Where(candidate => candidate.Name == actionName)
                .Single(candidate => candidate.GetCustomAttribute<HttpPostAttribute>() != null);

            Assert.NotNull(method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
        }
    }
}
