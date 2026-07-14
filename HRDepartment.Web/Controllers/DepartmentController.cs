using HRDepartment.Web.Models;
using HRDepartment.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRDepartment.Web.Controllers;

[Authorize]
public class DepartmentController : Controller
{
    private readonly ApiService _api;

    public DepartmentController(ApiService api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var result =
            await _api.GetAsync<DepartmentResponse>("api/Department");

        return View(result!.Data);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(DepartmentViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _api.PostAsync("api/Department", model);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var result =
            await _api.GetAsync<DepartmentSingleResponse>($"api/Department/{id}");

        if (result == null || result.Data == null)
            return NotFound();

        return View(result.Data);
    }


    [HttpPost]
    public async Task<IActionResult> Edit(DepartmentViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _api.PutAsync("api/Department", model);

        TempData["Success"] = "Department updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _api.DeleteAsync($"api/Department/{id}");

        return RedirectToAction(nameof(Index));
    }
}