using HRDepartment.Application.DTOs.Employee;
using HRDepartment.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HRDepartment.API.DTOs;
using HRDepartment.API.Services;

namespace HRDepartment.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly FileService _fileService;

    public EmployeeController(
        IEmployeeService employeeService,
        FileService fileService)
    {
        _employeeService = employeeService;
        _fileService = fileService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _employeeService.GetAllAsync();

        return Ok(new
        {
            Success = true,
            Message = "Employees fetched successfully.",
            Data = employees
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);

        if (employee == null)
        {
            return NotFound(new
            {
                Success = false,
                Message = "Employee not found."
            });
        }

        return Ok(new
        {
            Success = true,
            Data = employee
        });
    }

    //[Authorize(Roles = "Admin")]
    //[HttpPost]
    //public async Task<IActionResult> Create(CreateEmployeeDto dto)
    //{
    //    await _employeeService.CreateAsync(dto);

    //    return Ok(new
    //    {
    //        Success = true,
    //        Message = "Employee created successfully."
    //    });
    //}

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateEmployeeDto dto)
    {
        var authHeader = Request.Headers["Authorization"].ToString();

        if (string.IsNullOrEmpty(authHeader))
        {
            return Unauthorized("Authorization header missing");
        }

        await _employeeService.CreateAsync(dto);

        return Ok(new
        {
            Success = true,
            Message = "Employee created successfully."
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut]
    public async Task<IActionResult> Update(UpdateEmployeeDto dto)
    {
        await _employeeService.UpdateAsync(dto);

        return Ok(new
        {
            Success = true,
            Message = "Employee updated successfully."
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _employeeService.DeleteAsync(id);

        return Ok(new
        {
            Success = true,
            Message = "Employee deleted successfully."
        });
    }

    [HttpPost("UploadPhoto")]
    public async Task<IActionResult> UploadPhoto([FromForm] UploadEmployeePhotoDto dto)
    {
        var photoPath = await _fileService.UploadEmployeePhotoAsync(dto.Photo);

        await _employeeService.UpdatePhotoAsync(dto.EmployeeId, photoPath);

        return Ok(new
        {
            Success = true,
            Message = "Photo uploaded successfully.",
            Photo = photoPath
        });
    }

    [HttpGet("Search")]
    public async Task<IActionResult> Search(
    [FromQuery] EmployeeSearchDto dto)
    {
        var result = await _employeeService.SearchAsync(dto);

        return Ok(new
        {
            Success = true,
            Message = "Employees fetched successfully.",
            TotalRecords = result.TotalRecords,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            Data = result.Data
        });
    }
}