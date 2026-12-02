using System.Reflection;
using HelpDeskIA.Web.Controllers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class ApiTicketsControllerTests
{
    [Fact]
    public void ApiUsesBearerAuthentication()
    {
        var authorize = typeof(ApiTicketsController).GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(authorize);
        Assert.Equal(JwtBearerDefaults.AuthenticationScheme, authorize.AuthenticationSchemes);
    }

    [Fact]
    public void ApiExposesCollectionDetailAndCreateRoutes()
    {
        Assert.NotNull(typeof(ApiTicketsController).GetMethod(nameof(ApiTicketsController.GetAll)));
        Assert.NotNull(typeof(ApiTicketsController).GetMethod(nameof(ApiTicketsController.GetById)));
        Assert.NotNull(typeof(ApiTicketsController).GetMethod(nameof(ApiTicketsController.Create)));
    }

    [Fact]
    public void CreateUsesPostAndJson()
    {
        var method = typeof(ApiTicketsController).GetMethod(nameof(ApiTicketsController.Create));

        Assert.NotNull(method);
        Assert.NotNull(method.GetCustomAttribute<HttpPostAttribute>());
        Assert.NotNull(method.GetCustomAttribute<ConsumesAttribute>());
    }
}
