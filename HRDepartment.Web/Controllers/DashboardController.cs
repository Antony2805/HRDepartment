using HRDepartment.Web.Models;
using HRDepartment.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRDepartment.Web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApiService _api;

    public DashboardController(ApiService api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var response =
            await _api.GetAsync<ApiResponse<DashboardViewModel>>(
                "api/Dashboard");

        return View(response!.Data);
    }
}