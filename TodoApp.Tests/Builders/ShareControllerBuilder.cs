using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using TodoApp.Web.Controllers;
using TodoApp.Web.Services;

namespace TodoApp.Tests.Builders;

internal sealed class ShareControllerBuilder
{
    public Mock<IShareApiClient> ShareApiClient { get; } = new();
    private string _userId = "user-1";

    public ShareControllerBuilder WithUserId(string userId)
    {
        _userId = userId;
        return this;
    }

    public ShareController Build()
    {
        var controller = new ShareController(ShareApiClient.Object);

        var httpContext = new DefaultHttpContext
        {
            User = CreateUser(_userId)
        };

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());

        return controller;
    }

    private static ClaimsPrincipal CreateUser(string userId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId)
        };
        var identity = new ClaimsIdentity(claims, "test");
        return new ClaimsPrincipal(identity);
    }
}
