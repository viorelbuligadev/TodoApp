using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Api.Controllers;
using TodoApp.Api.Services;
using TodoApp.Api.Models;

namespace TodoApp.Tests.Builders;

internal sealed class AuthApiControllerBuilder
{
    public Mock<UserManager<ApplicationUser>> UserManager { get; }
    public Mock<ITokenService> TokenService { get; }
    public Mock<IEmailSender> EmailSender { get; } = new();

    public AuthApiControllerBuilder()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        UserManager = new Mock<UserManager<ApplicationUser>>(
            store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
        TokenService = new Mock<ITokenService>();

        TokenService
            .Setup(s => s.GenerateAccessToken(It.IsAny<ApplicationUser>()))
            .Returns(("fake-access-token", DateTime.UtcNow.AddMinutes(15)));

        TokenService
            .Setup(s => s.CreateRefreshTokenAsync(It.IsAny<string>()))
            .ReturnsAsync(new RefreshToken
            {
                Token = "fake-refresh-token",
                UserId = "u1",
                ExpiresAt = DateTime.UtcNow.AddDays(30)
            });
    }

    public AuthController Build()
    {
        var controller = new AuthController(UserManager.Object, TokenService.Object, EmailSender.Object);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        return controller;
    }

    public AuthController BuildWithUser(string userId, string jti)
    {
        var controller = new AuthController(UserManager.Object, TokenService.Object, EmailSender.Object);
        var claims = new[]
        {
            new Claim(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti, jti),
            new Claim(System.Security.Claims.ClaimTypes.NameIdentifier, userId)
        };

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new System.Security.Claims.ClaimsPrincipal(
                    new System.Security.Claims.ClaimsIdentity(claims, "Bearer"))
            }
        };

        return controller;
    }
}
