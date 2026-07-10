using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRDepartment.Application.DTOs.Auth;
using HRDepartment.Application.Interfaces;
using HRDepartment.Application.Security;
using HRDepartment.Domain.Entities;
using HRDepartment.Persistence.Repositories.Interfaces;

namespace HRDepartment.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(
        IUserRepository userRepository,
        IJwtService jwtService,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task RegisterAsync(RegisterDto dto)
    {
        var existingUser =
            await _userRepository.GetByUserNameAsync(dto.UserName);

        if (existingUser != null)
            throw new Exception("Username already exists.");

        var user = new User
        {
            UserName = dto.UserName,
            Email = dto.Email,
            PasswordHash = _passwordHasher.HashPassword(dto.Password),
            Role = dto.Role
        };

        await _userRepository.AddAsync(user);
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
    {
        var user =
            await _userRepository.GetByUserNameAsync(dto.UserName);

        if (user == null)
            throw new Exception("Invalid username or password.");

        bool isValid =
            _passwordHasher.VerifyPassword(dto.Password, user.PasswordHash);

        if (!isValid)
            throw new Exception("Invalid username or password.");

        string token =
            _jwtService.GenerateToken(
                user.UserName,
                user.Email,
                user.Role);

        return new LoginResponseDto
        {
            Success = true,
            Message = "Login successful.",
            Token = token,
            Expiration = DateTime.UtcNow.AddHours(1)
        };
    }
}
