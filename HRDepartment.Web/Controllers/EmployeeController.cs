using HRDepartment.Web.Models;
using HRDepartment.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRDepartment.Web.Controllers;

[Authorize]
public class EmployeeController : Controller
{
    private readonly ApiService _api;

    public EmployeeController(ApiService api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var result =
            await _api.GetAsync<EmployeeResponse>("api/Employee");

        return View(result!.Data);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);

            ViewBag.Errors = string.Join("<br/>", errors);

            return View(model);
        }

        await _api.PostAsync("api/Employee", model);

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var result =
            await _api.GetAsync<EmployeeSingleResponse>($"api/Employee/{id}");

        if (result == null || result.Data == null)
            return NotFound();

        return View(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(EmployeeViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _api.PutAsync("api/Employee", model);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _api.DeleteAsync($"api/Employee/{id}");

        return RedirectToAction(nameof(Index));
    }
}