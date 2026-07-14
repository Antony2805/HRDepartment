using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRDepartment.Application.DTOs.Auth;
using HRDepartment.Application.DTOs.User;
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
    private readonly IMapper _mapper;

    public UserService(
        IUserRepository userRepository,
        IJwtService jwtService,
        IPasswordHasher passwordHasher,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
    }

    // ==========================
    // LOGIN
    // ==========================

    public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
    {
        var user =
            await _userRepository.GetByUserNameAsync(dto.UserName);

        if (user == null)
            throw new Exception("Invalid username or password.");

        bool isValid =
            _passwordHasher.VerifyPassword(
                dto.Password,
                user.PasswordHash);

        if (!isValid)
            throw new Exception("Invalid username or password.");

        var token =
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

    // ==========================
    // REGISTER
    // ==========================

    public async Task RegisterAsync(RegisterDto dto)
    {
        var existing =
            await _userRepository.GetByUserNameAsync(dto.UserName);

        if (existing != null)
            throw new Exception("Username already exists.");

        var user = new User
        {
            UserName = dto.UserName,
            Email = dto.Email,
            PasswordHash = _passwordHasher.HashPassword(dto.Password),
            Role = dto.Role,
            IsActive = true
        };

        await _userRepository.AddAsync(user);
    }

    // ==========================
    // GET ALL
    // ==========================

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users =
            await _userRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    // ==========================
    // GET BY ID
    // ==========================

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user =
            await _userRepository.GetByIdAsync(id);

        if (user == null)
            return null;

        return _mapper.Map<UserDto>(user);
    }

    // ==========================
    // CREATE
    // ==========================

    public async Task CreateAsync(CreateUserDto dto)
    {
        var existing =
            await _userRepository.GetByUserNameAsync(dto.UserName);

        if (existing != null)
            throw new Exception("Username already exists.");

        var user =
            _mapper.Map<User>(dto);

        user.PasswordHash =
            _passwordHasher.HashPassword(dto.Password);

        await _userRepository.AddAsync(user);
    }

    // ==========================
    // UPDATE
    // ==========================

    public async Task UpdateAsync(UpdateUserDto dto)
    {
        var user =
            await _userRepository.GetByIdAsync(dto.UserId);

        if (user == null)
            throw new Exception("User not found.");

        _mapper.Map(dto, user);

        await _userRepository.UpdateAsync(user);
    }

    // ==========================
    // DELETE
    // ==========================

    public async Task DeleteAsync(int id)
    {
        await _userRepository.DeleteAsync(id);
    }

    public async Task ChangePasswordAsync(ChangePasswordDto dto)
    {
        var user =
            await _userRepository.GetByIdAsync(dto.UserId);

        if (user == null)
            throw new Exception("User not found.");

        bool valid =
            _passwordHasher.VerifyPassword(
                dto.CurrentPassword,
                user.PasswordHash);

        if (!valid)
            throw new Exception("Current password is incorrect.");

        user.PasswordHash =
            _passwordHasher.HashPassword(dto.NewPassword);

        await _userRepository.UpdateAsync(user);
    }
}