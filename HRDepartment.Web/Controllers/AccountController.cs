using HRDepartment.Web.Models;
using HRDepartment.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;

namespace HRDepartment.Web.Controllers;

public class AccountController : Controller
{
    private readonly ApiService _api;

    public AccountController(ApiService api)
    {
        _api = api;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
                return View(model);

            var json = await _api.PostAsync("api/Auth/login", model);

            var login = JsonConvert.DeserializeObject<LoginResponse>(json);

            if (login == null)
            {
                ViewBag.Error = "Unable to deserialize LoginResponse.";
                return View(model);
            }

            // TEMPORARY DEBUG
            if (string.IsNullOrWhiteSpace(login.Token))
            {
                return Content(
                    $"Success : {login.Success}\n" +
                    $"Message : {login.Message}\n" +
                    $"Token   : {(login.Token == null ? "NULL" : login.Token)}");
            }

            // Save JWT into Session
            HttpContext.Session.SetString("JWToken", login.Token);

            // Verify it was saved
            var savedToken = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrWhiteSpace(savedToken))
            {
                return Content("Token was NOT saved into Session.");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, model.UserName)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Dashboard");
        }
        catch (Exception ex)
        {
            return Content(ex.ToString());
        }
    }

    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();

        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Login");
    }
}