using HRDepartment.Application.DTOs.Designation;
using HRDepartment.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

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
        var data = await _designationService.GetAllAsync();
        return Ok(data);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _designationService.GetByIdAsync(id);

        if (data == null)
            return NotFound();

        return Ok(data);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateDesignationDto dto)
    {
        await _designationService.CreateAsync(dto);

        return Ok(new
        {
            Success = true,
            Message = "Designation created successfully."
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut]
    public async Task<IActionResult> Update(UpdateDesignationDto dto)
    {
        await _designationService.UpdateAsync(dto);

        return Ok(new
        {
            Success = true,
            Message = "Designation updated successfully."
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _designationService.DeleteAsync(id);

        return Ok(new
        {
            Success = true,
            Message = "Designation deleted successfully."
        });
    }
}
