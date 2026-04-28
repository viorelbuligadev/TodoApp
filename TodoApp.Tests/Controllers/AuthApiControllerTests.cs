using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Api.Dto;
using TodoApp.Api.Services;
using TodoApp.Tests.Builders;
using TodoApp.Api.Models;

namespace TodoApp.Tests.Controllers;

public class AuthApiControllerTests
{
    [Fact]
    public async Task Register_ValidRequest_ReturnsOkWithToken()
    {
        var builder = new AuthApiControllerBuilder();
        builder.UserManager.Setup(m => m.FindByEmailAsync("new@test.com"))
            .ReturnsAsync((ApplicationUser?)null);
        builder.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), "Password1"))
            .ReturnsAsync(IdentityResult.Success);
        var controller = builder.Build();

        var result = await controller.Register(new RegisterRequest { Email = "new@test.com", Password = "Password1" });

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<TokenResponse>(ok.Value);
        Assert.False(string.IsNullOrEmpty(response.AccessToken));
        Assert.Equal("new@test.com", response.Email);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsConflict()
    {
        var builder = new AuthApiControllerBuilder();
        builder.UserManager.Setup(m => m.FindByEmailAsync("existing@test.com"))
            .ReturnsAsync(new ApplicationUser { Email = "existing@test.com" });
        var controller = builder.Build();

        var result = await controller.Register(new RegisterRequest { Email = "existing@test.com", Password = "Password1" });

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task Register_IdentityError_ReturnsBadRequest()
    {
        var builder = new AuthApiControllerBuilder();
        builder.UserManager.Setup(m => m.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((ApplicationUser?)null);
        builder.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Weak password" }));
        var controller = builder.Build();

        var result = await controller.Register(new RegisterRequest { Email = "x@test.com", Password = "weak" });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        var user = new ApplicationUser { Id = "u1", Email = "user@test.com", UserName = "user@test.com" };
        var builder = new AuthApiControllerBuilder();
        builder.UserManager.Setup(m => m.FindByEmailAsync("user@test.com")).ReturnsAsync(user);
        builder.UserManager.Setup(m => m.CheckPasswordAsync(user, "Password1")).ReturnsAsync(true);
        var controller = builder.Build();

        var result = await controller.Login(new LoginRequest { Email = "user@test.com", Password = "Password1" });

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<TokenResponse>(ok.Value);
        Assert.False(string.IsNullOrEmpty(response.AccessToken));
        Assert.False(string.IsNullOrEmpty(response.RefreshToken));
        Assert.Equal("u1", response.UserId);
    }

    [Fact]
    public async Task Login_UserNotFound_ReturnsUnauthorized()
    {
        var builder = new AuthApiControllerBuilder();
        builder.UserManager.Setup(m => m.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((ApplicationUser?)null);
        var controller = builder.Build();

        var result = await controller.Login(new LoginRequest { Email = "ghost@test.com", Password = "Password1" });

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        var user = new ApplicationUser { Email = "user@test.com" };
        var builder = new AuthApiControllerBuilder();
        builder.UserManager.Setup(m => m.FindByEmailAsync("user@test.com")).ReturnsAsync(user);
        builder.UserManager.Setup(m => m.CheckPasswordAsync(user, It.IsAny<string>())).ReturnsAsync(false);
        var controller = builder.Build();

        var result = await controller.Login(new LoginRequest { Email = "user@test.com", Password = "wrong" });

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task Refresh_ValidToken_ReturnsNewTokens()
    {
        var user = new ApplicationUser { Id = "u1", Email = "user@test.com" };
        var newRefreshToken = new RefreshToken
        {
            Token = "new-refresh-token",
            UserId = "u1",
            ExpiresAt = DateTime.UtcNow.AddDays(30)
        };
        var builder = new AuthApiControllerBuilder();
        builder.TokenService
            .Setup(s => s.RefreshAsync("old-refresh-token"))
            .ReturnsAsync((user, "new-access-token", DateTime.UtcNow.AddMinutes(15), newRefreshToken));
        var controller = builder.Build();

        var result = await controller.Refresh(new RefreshRequest { RefreshToken = "old-refresh-token" });

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<TokenResponse>(ok.Value);
        Assert.Equal("new-access-token", response.AccessToken);
        Assert.Equal("new-refresh-token", response.RefreshToken);
        Assert.Equal("user@test.com", response.Email);
    }

    [Fact]
    public async Task Refresh_InvalidToken_ReturnsUnauthorized()
    {
        var builder = new AuthApiControllerBuilder();
        builder.TokenService
            .Setup(s => s.RefreshAsync(It.IsAny<string>()))
            .ReturnsAsync(
                ((ApplicationUser user, string accessToken, DateTime accessTokenExpiresAt, RefreshToken newRefreshToken)?)null);
        var controller = builder.Build();

        var result = await controller.Refresh(new RefreshRequest { RefreshToken = "expired-token" });

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task Logout_ValidToken_ReturnsNoContent()
    {
        const string jti = "test-jti-123";
        var builder = new AuthApiControllerBuilder();
        builder.TokenService
            .Setup(s => s.RevokeAsync(jti, "some-refresh-token"))
            .Returns(Task.CompletedTask);
        var controller = builder.BuildWithUser("u1", jti);

        var result = await controller.Logout(new LogoutRequest { RefreshToken = "some-refresh-token" });

        Assert.IsType<NoContentResult>(result);
        builder.TokenService.Verify(s => s.RevokeAsync(jti, "some-refresh-token"), Times.Once);
    }
}
