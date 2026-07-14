using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRDepartment.Application.DTOs.Auth;
using HRDepartment.Application.DTOs.User;

namespace HRDepartment.Application.Interfaces;

public interface IUserService
{
    // Authentication
    Task RegisterAsync(RegisterDto dto);

    Task<LoginResponseDto> LoginAsync(LoginDto dto);

    // CRUD
    Task<IEnumerable<UserDto>> GetAllAsync();

    Task<UserDto?> GetByIdAsync(int id);

    Task CreateAsync(CreateUserDto dto);

    Task UpdateAsync(UpdateUserDto dto);

    Task DeleteAsync(int id);

    Task ChangePasswordAsync(ChangePasswordDto dto);
}