using HRDepartment.Application.Common;
using HRDepartment.Application.DTOs.Designation;
using HRDepartment.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRDepartment.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DesignationController : ControllerBase
{
    private readonly IDesignationService _designationService;

    public DesignationController(IDesignationService designationService)
    {
        _designationService = designationService;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var designations =
            await _designationService.GetAllAsync();

        return Ok(new ApiResponse<IEnumerable<DesignationDto>>
        {
            Success = true,
            Message = "Designation List",
            Data = designations
        });
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var designation =
            await _designationService.GetByIdAsync(id);

        if (designation == null)
            return NotFound();

        return Ok(new ApiResponse<DesignationDto>
        {
            Success = true,
            Message = "Designation Found",
            Data = designation
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateDesignationDto dto)
    {
        await _designationService.CreateAsync(dto);

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Designation created successfully.",
            Data = "Success"
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut]
    public async Task<IActionResult> Update(UpdateDesignationDto dto)
    {
        await _designationService.UpdateAsync(dto);

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Designation updated successfully.",
            Data = "Updated"
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _designationService.DeleteAsync(id);

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Designation deleted successfully.",
            Data = "Deleted"
        });
    }
}