using System.Net.Http;
using System.Reflection;
using HelpDeskIA.Web.Controllers;
using HelpDeskIA.Web.ViewModels.Cuenta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class CuentaControllerTests
{
    [Fact]
    public void LoginAndRegisterGetAndPostAllowAnonymous()
    {
        AssertAllowAnonymous(nameof(CuentaController.Login), HttpMethod.Get);
        AssertAllowAnonymous(nameof(CuentaController.Login), HttpMethod.Post);
        AssertAllowAnonymous(nameof(CuentaController.Register), HttpMethod.Get);
        AssertAllowAnonymous(nameof(CuentaController.Register), HttpMethod.Post);
    }

    [Fact]
    public void LogoutRequiresAuthorizationAndPostAntiforgery()
    {
        var method = typeof(CuentaController).GetMethod(nameof(CuentaController.Logout));

        Assert.NotNull(method);
        Assert.NotNull(method.GetCustomAttribute<AuthorizeAttribute>());
        Assert.NotNull(method.GetCustomAttribute<HttpPostAttribute>());
        Assert.NotNull(method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
    }

    [Fact]
    public void RegisterPasswordsMustMatch()
    {
        var model = new RegisterViewModel
        {
            NombreCompleto = "Usuario Prueba",
            Email = "usuario@ejemplo.com",
            Password = "Segura1!",
            ConfirmPassword = "Diferente1!",
        };

        var passwordProperty = typeof(RegisterViewModel).GetProperty(nameof(RegisterViewModel.ConfirmPassword));
        var compare = passwordProperty?.GetCustomAttribute<System.ComponentModel.DataAnnotations.CompareAttribute>();

        Assert.NotNull(compare);
        Assert.Equal(nameof(RegisterViewModel.Password), compare.OtherProperty);
        Assert.False(string.IsNullOrWhiteSpace(model.Email));
    }

    private static void AssertAllowAnonymous(string methodName, System.Net.Http.HttpMethod httpMethod)
    {
        var overloads = typeof(CuentaController)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public)
            .Where(method => method.Name == methodName);

        var method = overloads.Single(candidate =>
            httpMethod == System.Net.Http.HttpMethod.Get
                ? candidate.GetCustomAttribute<HttpGetAttribute>() != null
                : candidate.GetCustomAttribute<HttpPostAttribute>() != null);

        Assert.NotNull(method.GetCustomAttribute<AllowAnonymousAttribute>());

        if (httpMethod == System.Net.Http.HttpMethod.Post)
        {
            Assert.NotNull(method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
        }
        else
        {
            Assert.Null(method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
        }
    }
}
