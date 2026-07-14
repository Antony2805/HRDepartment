using HRDepartment.Web.Models;
using HRDepartment.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HRDepartment.Web.Controllers;

[Authorize]
public class DesignationController : Controller
{
    private readonly ApiService _api;

    public DesignationController(ApiService api)
    {
        _api = api;
    }

    // ==========================================
    // LIST
    // ==========================================

    public async Task<IActionResult> Index()
    {
        var result =
            await _api.GetAsync<DesignationResponse>("api/Designation");

        return View(result!.Data);
    }

    // ==========================================
    // CREATE
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadDepartments();

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(DesignationViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadDepartments();

            return View(model);
        }

        await _api.PostAsync("api/Designation", model);

        TempData["Success"] = "Designation created successfully.";

        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // EDIT
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        await LoadDepartments();

        var result =
            await _api.GetAsync<DesignationSingleResponse>(
                $"api/Designation/{id}");

        if (result == null || result.Data == null)
            return NotFound();

        return View(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(DesignationViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadDepartments();

            return View(model);
        }

        await _api.PutAsync("api/Designation", model);

        TempData["Success"] = "Designation updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // DELETE
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        await _api.DeleteAsync($"api/Designation/{id}");

        TempData["Success"] = "Designation deleted successfully.";

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDepartments()
    {
        var result =
            await _api.GetAsync<DepartmentResponse>("api/Department");

        ViewBag.Departments =
            result!.Data.Select(x => new SelectListItem
            {
                Value = x.DepartmentId.ToString(),
                Text = x.DepartmentName
            }).ToList();
    }
}