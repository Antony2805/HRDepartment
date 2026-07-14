using HRDepartment.Web.Models;
using HRDepartment.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRDepartment.Web.Controllers;

[Authorize]
public class UserController : Controller
{
    private readonly ApiService _api;

    public UserController(ApiService api)
    {
        _api = api;
    }

    // ==========================================
    // LIST
    // ==========================================

    public async Task<IActionResult> Index()
    {
        var result =
            await _api.GetAsync<UserResponse>("api/User");

        return View(result!.Data);
    }

    // ==========================================
    // CREATE
    // ==========================================

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(UserViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _api.PostAsync("api/User", model);

        TempData["Success"] = "User created successfully.";

        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // EDIT
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result =
            await _api.GetAsync<UserSingleResponse>($"api/User/{id}");

        if (result == null || result.Data == null)
            return NotFound();

        return View(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UserViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _api.PutAsync("api/User", model);

        TempData["Success"] = "User updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult ChangePassword(int id)
    {
        return View(new ChangePasswordViewModel
        {
            UserId = id
        });
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _api.PutAsync(
            "api/User/ChangePassword",
            model);

        TempData["Success"] =
            "Password changed successfully.";

        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // DELETE
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        await _api.DeleteAsync($"api/User/{id}");

        TempData["Success"] = "User deleted successfully.";

        return RedirectToAction(nameof(Index));
    }
}