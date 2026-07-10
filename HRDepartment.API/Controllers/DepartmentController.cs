using HRDepartment.Application.Common;
using HRDepartment.Application.DTOs.Department;
using HRDepartment.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HRDepartment.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var departments = await _departmentService.GetAllAsync();
        return Ok(new ApiResponse<IEnumerable<DepartmentDto>>
        {
            Success = true,
            Message = "Department List",
            Data = departments
        });
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var department = await _departmentService.GetByIdAsync(id);

        if (department == null)
            return NotFound();

        return Ok(new ApiResponse<DepartmentDto>
        {
            Success = true,
            Message = "Department Found",
            Data = department
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateDepartmentDto dto)
    {
        await _departmentService.CreateAsync(dto);
        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Department created successfully.",
            Data = "Success"
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut]
    public async Task<IActionResult> Update(UpdateDepartmentDto dto)
    {
        await _departmentService.UpdateAsync(dto);
        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Department updated successfully.",
            Data = "Updated"
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _departmentService.DeleteAsync(id);
        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Department deleted successfully.",
            Data = "Deleted"
        });
    }
}