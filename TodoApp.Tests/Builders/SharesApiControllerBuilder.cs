using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Api.Controllers;
using TodoApp.Api.Models;
using TodoApp.Api.Services;

namespace TodoApp.Tests.Builders;

internal sealed class SharesApiControllerBuilder
{
    public Mock<IShareService> ShareService { get; } = new();
    private string _userId = "user-1";

    public SharesApiControllerBuilder WithUserId(string userId)
    {
        _userId = userId;
        return this;
    }

    public SharesController Build()
    {
        var controller = new SharesController(ShareService.Object);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = CreateUser(_userId)
            }
        };

        return controller;
    }

    private static ClaimsPrincipal CreateUser(string userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }
}
