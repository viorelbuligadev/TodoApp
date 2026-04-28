using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using TodoApp.Web.Controllers;
using TodoApp.Web.Services;

namespace TodoApp.Tests.Builders;

internal sealed class SubtaskControllerBuilder
{
    public Mock<ISubtaskApiClient> SubtaskApiClient { get; } = new();
    private string _userId = "user-1";

    public SubtaskControllerBuilder WithUserId(string userId)
    {
        _userId = userId;
        return this;
    }

    public SubtaskController Build()
    {
        var controller = new SubtaskController(SubtaskApiClient.Object);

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
