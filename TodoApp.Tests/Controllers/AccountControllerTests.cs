using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Tests.Builders;
using TodoApp.Web.Controllers;
using TodoApp.Web.Models;
using TodoApp.Web.Services;

namespace TodoApp.Tests.Controllers;

public class AccountControllerTests
{
    [Fact]
    public void Register_Get_ReturnsViewWithEmptyViewModel()
    {
        var sut = new AccountControllerBuilder().Build();

        var result = sut.Register();

        var view = Assert.IsType<ViewResult>(result);
        Assert.IsType<RegisterViewModel>(view.Model);
    }

    [Fact]
    public async Task Register_Post_InvalidModel_ReturnsViewWithModel()
    {
        var sut = new AccountControllerBuilder().Build();
        sut.ModelState.AddModelError("Email", "Required");
        var model = new RegisterViewModel();

        var result = await sut.Register(model);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(model, view.Model);
    }

    [Fact]
    public async Task Register_Post_ValidModel_CreatesUserSignsInAndRedirectsToIndex()
    {
        var builder = new AccountControllerBuilder();
        var model = new RegisterViewModel { Email = "user@test.com", Password = "Pass123!" };

        builder.AuthApiClient
            .Setup(a => a.RegisterAsync(model.Email, model.Password))
            .ReturnsAsync(new ApiTokenResponse
            {
                UserId = "u1",
                Email = model.Email,
                AccessToken = "access",
                RefreshToken = "refresh",
                AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(15)
            });

        var result = await builder.Build().Register(model);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Todo", redirect.ControllerName);
    }

    [Fact]
    public async Task Register_Post_ApiReturnsNull_ReturnsViewWithError()
    {
        var builder = new AccountControllerBuilder();
        var model = new RegisterViewModel { Email = "user@test.com", Password = "Pass123!" };
        builder.AuthApiClient.Setup(a => a.RegisterAsync(model.Email, model.Password)).ReturnsAsync((ApiTokenResponse?)null);

        var sut = builder.Build();
        var result = await sut.Register(model);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(model, view.Model);
        Assert.False(sut.ModelState.IsValid);
    }

    [Fact]
    public void Login_Get_ReturnsViewWithEmptyViewModel()
    {
        var sut = new AccountControllerBuilder().Build();

        var result = sut.Login();

        var view = Assert.IsType<ViewResult>(result);
        Assert.IsType<LoginViewModel>(view.Model);
    }

    [Fact]
    public async Task Login_Post_InvalidModel_ReturnsViewWithModel()
    {
        var sut = new AccountControllerBuilder().Build();
        sut.ModelState.AddModelError("Email", "Required");
        var model = new LoginViewModel();

        var result = await sut.Login(model);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(model, view.Model);
    }

    [Fact]
    public async Task Login_Post_ValidCredentials_RedirectsToIndex()
    {
        var builder = new AccountControllerBuilder();
        var model = new LoginViewModel { Email = "user@test.com", Password = "Pass123!" };
        builder.AuthApiClient
            .Setup(a => a.LoginAsync(model.Email, model.Password))
            .ReturnsAsync(new ApiTokenResponse
            {
                UserId = "u1",
                Email = model.Email,
                AccessToken = "access",
                RefreshToken = "refresh",
                AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(15)
            });

        var result = await builder.Build().Login(model);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Todo", redirect.ControllerName);
    }

    [Fact]
    public async Task Login_Post_InvalidCredentials_ReturnsViewWithError()
    {
        var builder = new AccountControllerBuilder();
        var model = new LoginViewModel { Email = "user@test.com", Password = "wrong" };
        builder.AuthApiClient.Setup(a => a.LoginAsync(model.Email, model.Password)).ReturnsAsync((ApiTokenResponse?)null);

        var sut = builder.Build();
        var result = await sut.Login(model);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(model, view.Model);
        Assert.False(sut.ModelState.IsValid);
    }

    [Fact]
    public async Task Logout_Post_SignsOutAndRedirectsToLogin()
    {
        var builder = new AccountControllerBuilder();

        var result = await builder.Build().Logout();

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(AccountController.Login), redirect.ActionName);
        builder.AuthService.Verify(
            a => a.SignOutAsync(It.IsAny<HttpContext>(), CookieAuthenticationDefaults.AuthenticationScheme, null),
            Times.Once);
    }

    [Fact]
    public void ForgotPassword_Get_ReturnsViewWithEmptyViewModel()
    {
        var sut = new AccountControllerBuilder().Build();

        var result = sut.ForgotPassword();

        var view = Assert.IsType<ViewResult>(result);
        Assert.IsType<ForgotPasswordViewModel>(view.Model);
    }

    [Fact]
    public async Task ForgotPassword_Post_InvalidModel_ReturnsViewWithModel()
    {
        var sut = new AccountControllerBuilder().Build();
        sut.ModelState.AddModelError("Email", "Required");
        var model = new ForgotPasswordViewModel();

        var result = await sut.ForgotPassword(model);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(model, view.Model);
    }

    [Fact]
    public async Task ForgotPassword_Post_ValidModel_CallsApiClientAndReturnsConfirmation()
    {
        var builder = new AccountControllerBuilder();
        var model = new ForgotPasswordViewModel { Email = "user@test.com" };
        builder.AuthApiClient
            .Setup(a => a.ForgotPasswordAsync(model.Email, It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        var result = await builder.Build().ForgotPassword(model);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("ForgotPasswordConfirmation", view.ViewName);
        builder.AuthApiClient.Verify(a => a.ForgotPasswordAsync(model.Email, It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public void ResetPassword_Get_ReturnsViewWithEmailAndToken()
    {
        var sut = new AccountControllerBuilder().Build();

        var result = sut.ResetPassword("user@test.com", "token-xyz");

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ResetPasswordViewModel>(view.Model);
        Assert.Equal("user@test.com", model.Email);
        Assert.Equal("token-xyz", model.Token);
    }

    [Fact]
    public async Task ResetPassword_Post_InvalidModel_ReturnsViewWithModel()
    {
        var sut = new AccountControllerBuilder().Build();
        sut.ModelState.AddModelError("Password", "Required");
        var model = new ResetPasswordViewModel();

        var result = await sut.ResetPassword(model);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(model, view.Model);
    }

    [Fact]
    public async Task ResetPassword_Post_Success_ReturnsConfirmation()
    {
        var builder = new AccountControllerBuilder();
        var model = new ResetPasswordViewModel { Email = "user@test.com", Token = "valid-token", Password = "NewPass1!" };
        builder.AuthApiClient
            .Setup(a => a.ResetPasswordAsync(model.Email, model.Token, model.Password))
            .ReturnsAsync(new List<string>());

        var result = await builder.Build().ResetPassword(model);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("ResetPasswordConfirmation", view.ViewName);
    }

    [Fact]
    public async Task ResetPassword_Post_Failure_ReturnsViewWithErrors()
    {
        var builder = new AccountControllerBuilder();
        var model = new ResetPasswordViewModel { Email = "user@test.com", Token = "bad-token", Password = "NewPass1!" };
        builder.AuthApiClient
            .Setup(a => a.ResetPasswordAsync(model.Email, model.Token, model.Password))
            .ReturnsAsync(new List<string> { "Invalid token." });

        var sut = builder.Build();
        var result = await sut.ResetPassword(model);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(model, view.Model);
        Assert.False(sut.ModelState.IsValid);
    }
}
