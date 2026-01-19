using System.Security.Claims;
using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth0.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public async Task Login(string returnUrl = "/")
    {
        var props = new LoginAuthenticationPropertiesBuilder()
            .WithRedirectUri(returnUrl)
            .Build();

        await HttpContext.ChallengeAsync(Auth0Constants.AuthenticationScheme, props);
    }

    [Authorize]
    [HttpGet]
    public IActionResult Profile()
    {
        return View(new
        {
            Name = User.Identity?.Name,
            EmailAddress = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email || c.Type == "email")?.Value,
            ProfileImage = User.Claims.FirstOrDefault(c => c.Type == "picture")?.Value
        });
    }

  
    [Authorize]
    [HttpGet("/claims")]
    public IActionResult ClaimsDebug()
    {
        return Content(string.Join("\n", User.Claims.Select(c => $"{c.Type} = {c.Value}")));
    }

    [Authorize]
    [HttpGet]
    public async Task Logout()
    {
        var props = new LogoutAuthenticationPropertiesBuilder()
            .WithRedirectUri(Url.Action("Index", "Home")!)
            .Build();

        await HttpContext.SignOutAsync(Auth0Constants.AuthenticationScheme, props);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
