using HRDepartment.Application.Common;
using HRDepartment.Application.DTOs.User;
using HRDepartment.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRDepartment.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    // ============================================
    // GET ALL USERS
    // ============================================

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllAsync();

        return Ok(new ApiResponse<IEnumerable<UserDto>>
        {
            Success = true,
            Message = "User List",
            Data = users
        });
    }

    // ============================================
    // GET USER BY ID
    // ============================================

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        if (user == null)
            return NotFound(new ApiResponse<string>
            {
                Success = false,
                Message = "User not found."
            });

        return Ok(new ApiResponse<UserDto>
        {
            Success = true,
            Message = "User Found",
            Data = user
        });
    }

    // ============================================
    // CREATE USER
    // ============================================

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateUserDto dto)
    {
        await _userService.CreateAsync(dto);

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "User created successfully.",
            Data = "Success"
        });
    }

    // ============================================
    // UPDATE USER
    // ============================================

    [Authorize(Roles = "Admin")]
    [HttpPut]
    public async Task<IActionResult> Update(UpdateUserDto dto)
    {
        await _userService.UpdateAsync(dto);

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "User updated successfully.",
            Data = "Updated"
        });
    }

    // ============================================
    // DELETE USER
    // ============================================

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _userService.DeleteAsync(id);

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "User deleted successfully.",
            Data = "Deleted"
        });
    }

    [Authorize]
    [HttpPut("ChangePassword")]
    public async Task<IActionResult> ChangePassword(
    ChangePasswordDto dto)
    {
        await _userService.ChangePasswordAsync(dto);

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Password changed successfully.",
            Data = "Success"
        });
    }
}