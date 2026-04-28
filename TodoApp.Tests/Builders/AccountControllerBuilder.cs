using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TodoApp.Web.Controllers;
using TodoApp.Web.Services;

namespace TodoApp.Tests.Builders;

internal sealed class AccountControllerBuilder
{
    public Mock<IAuthApiClient> AuthApiClient { get; } = new();
    public Mock<IAuthenticationService> AuthService { get; } = new();

    public AccountControllerBuilder()
    {
        AuthService
            .Setup(a => a.SignInAsync(
                It.IsAny<HttpContext>(),
                It.IsAny<string?>(),
                It.IsAny<ClaimsPrincipal>(),
                It.IsAny<AuthenticationProperties?>()))
            .Returns(Task.CompletedTask);

        AuthService
            .Setup(a => a.SignOutAsync(
                It.IsAny<HttpContext>(),
                It.IsAny<string?>(),
                It.IsAny<AuthenticationProperties?>()))
            .Returns(Task.CompletedTask);
    }

    public AccountController Build()
    {
        var tempDataProviderMock = new Mock<ITempDataProvider>();
        tempDataProviderMock.Setup(p => p.LoadTempData(It.IsAny<HttpContext>()))
            .Returns(new Dictionary<string, object?>());

        var tempDataFactoryMock = new Mock<ITempDataDictionaryFactory>();

        var services = new ServiceCollection();
        services.AddSingleton(AuthService.Object);
        services.AddSingleton(tempDataFactoryMock.Object);

        var httpContext = new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider()
        };
        httpContext.Request.Scheme = "https";

        var tempDataDict = new TempDataDictionary(httpContext, tempDataProviderMock.Object);
        tempDataFactoryMock.Setup(f => f.GetTempData(It.IsAny<HttpContext>())).Returns(tempDataDict);

        var controller = new AccountController(AuthApiClient.Object);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        controller.TempData = tempDataDict;

        var urlHelperMock = new Mock<IUrlHelper>();
        urlHelperMock
            .Setup(u => u.Action(It.IsAny<UrlActionContext>()))
            .Returns("https://todoapp.local/Account/ResetPassword");

        controller.Url = urlHelperMock.Object;

        return controller;
    }
}
