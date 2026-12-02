using System.Reflection;
using HelpDeskIA.Web.Controllers;
using HelpDeskIA.Web.ViewModels.Cuenta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HelpDeskIA.Web.Tests;

public sealed class PasswordResetTests
{
    [Fact]
    public void ResetRequestAndResetEndpointsAreAnonymous()
    {
        AssertAnonymousPost(nameof(CuentaController.VerifyEmail));
        AssertAnonymousPost(nameof(CuentaController.ResetPassword));
    }

    [Fact]
    public void ChangePasswordRequiresAuthenticatedPost()
    {
        var method = typeof(CuentaController)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public)
            .Single(candidate => candidate.Name == nameof(CuentaController.ChangePassword)
                && candidate.GetCustomAttribute<HttpPostAttribute>() != null);

        Assert.NotNull(method);
        Assert.NotNull(method.GetCustomAttribute<AuthorizeAttribute>());
        Assert.NotNull(method.GetCustomAttribute<HttpPostAttribute>());
        Assert.NotNull(method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
    }

    [Fact]
    public void PasswordModelsRequireMatchingConfirmation()
    {
        AssertMatchingPassword("ResetPasswordViewModel", typeof(ResetPasswordViewModel));
        AssertMatchingPassword("ChangePasswordViewModel", typeof(ChangePasswordViewModel));
    }

    private static void AssertAnonymousPost(string methodName)
    {
        var method = typeof(CuentaController)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public)
            .Where(candidate => candidate.Name == methodName)
            .Single(candidate => candidate.GetCustomAttribute<HttpPostAttribute>() != null);

        Assert.NotNull(method.GetCustomAttribute<AllowAnonymousAttribute>());
        Assert.NotNull(method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
    }

    private static void AssertMatchingPassword(string name, Type modelType)
    {
        var property = modelType.GetProperty("ConfirmPassword");

        Assert.NotNull(property);
        Assert.NotNull(property.GetCustomAttribute<System.ComponentModel.DataAnnotations.CompareAttribute>());
        Assert.False(string.IsNullOrWhiteSpace(name));
    }
}
