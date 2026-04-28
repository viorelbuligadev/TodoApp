using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Web.Models;
using TodoApp.Web.Services;

namespace TodoApp.Web.Controllers;

public class AccountController : Controller
{
    private readonly IAuthApiClient _authApiClient;

    public AccountController(IAuthApiClient authApiClient)
    {
        _authApiClient = authApiClient;
    }

    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var tokenResponse = await _authApiClient.RegisterAsync(model.Email, model.Password);

        if (tokenResponse is null)
        {
            ModelState.AddModelError(string.Empty, "Registration failed. The email may already be in use.");
            return View(model);
        }

        await SignInWithTokenAsync(tokenResponse);
        return RedirectToAction("Index", "Todo");
    }

    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var tokenResponse = await _authApiClient.LoginAsync(model.Email, model.Password);

        if (tokenResponse is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        await SignInWithTokenAsync(tokenResponse, model.RememberMe);
        return RedirectToAction("Index", "Todo");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var callbackBase = Url.Action(nameof(ResetPassword), "Account", null, Request.Scheme)!;
        await _authApiClient.ForgotPasswordAsync(model.Email, callbackBase);

        return View("ForgotPasswordConfirmation");
    }

    public IActionResult ResetPassword(string email, string token)
    {
        return View(new ResetPasswordViewModel { Email = email, Token = token });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var errors = await _authApiClient.ResetPasswordAsync(model.Email, model.Token, model.Password);

        if (errors.Count > 0)
        {
            foreach (var error in errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(model);
        }

        return View("ResetPasswordConfirmation");
    }

    private async Task SignInWithTokenAsync(ApiTokenResponse tokenResponse, bool isPersistent = false)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, tokenResponse.UserId),
            new(ClaimTypes.Name, tokenResponse.Email),
            new(ClaimTypes.Email, tokenResponse.Email),
            new("access_token", tokenResponse.AccessToken),
            new("refresh_token", tokenResponse.RefreshToken),
            new("access_token_expiry", tokenResponse.AccessTokenExpiresAt.ToString("O"))
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = isPersistent });
    }
}
