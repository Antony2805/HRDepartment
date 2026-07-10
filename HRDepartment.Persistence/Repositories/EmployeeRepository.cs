using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRDepartment.Application.DTOs.Employee;
using HRDepartment.Domain.Entities;
using HRDepartment.Persistence.Context;
using HRDepartment.Persistence.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRDepartment.Persistence.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _context;

    public EmployeeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        return await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .FirstOrDefaultAsync(e => e.EmployeeId == id);
    }

    public async Task AddAsync(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Employee employee)
    {
        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee != null)
        {
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<PagedEmployeeDto> SearchAsync(EmployeeSearchDto dto)
    {
        var query = _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(dto.Search))
        {
            query = query.Where(e =>
                e.EmployeeCode.Contains(dto.Search) ||
                e.FirstName.Contains(dto.Search) ||
                (e.LastName != null && e.LastName.Contains(dto.Search)));
        }

        // Department Filter
        if (dto.DepartmentId.HasValue)
        {
            query = query.Where(e => e.DepartmentId == dto.DepartmentId.Value);
        }

        // Designation Filter
        if (dto.DesignationId.HasValue)
        {
            query = query.Where(e => e.DesignationId == dto.DesignationId.Value);
        }

        // Gender Filter
        if (!string.IsNullOrWhiteSpace(dto.Gender))
        {
            query = query.Where(e => e.Gender == dto.Gender);
        }

        // Active / Inactive
        if (dto.IsActive.HasValue)
        {
            query = query.Where(e => e.IsActive == dto.IsActive.Value);
        }

        // Sorting
        query = dto.SortBy.ToLower() switch
        {
            "employeecode" => dto.SortOrder.ToLower() == "desc"
                ? query.OrderByDescending(e => e.EmployeeCode)
                : query.OrderBy(e => e.EmployeeCode),

            "joiningdate" => dto.SortOrder.ToLower() == "desc"
                ? query.OrderByDescending(e => e.JoiningDate)
                : query.OrderBy(e => e.JoiningDate),

            "salary" => dto.SortOrder.ToLower() == "desc"
                ? query.OrderByDescending(e => e.Salary)
                : query.OrderBy(e => e.Salary),

            _ => dto.SortOrder.ToLower() == "desc"
                ? query.OrderByDescending(e => e.FirstName)
                : query.OrderBy(e => e.FirstName)
        };

        var totalRecords = await query.CountAsync();

        var employees = await query
            .Skip((dto.PageNumber - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .Select(e => new EmployeeDto
            {
                EmployeeId = e.EmployeeId,
                EmployeeCode = e.EmployeeCode,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Gender = e.Gender,
                Email = e.Email,
                Phone = e.Phone,
                DepartmentId = e.DepartmentId,
                DesignationId = e.DesignationId,
                JoiningDate = e.JoiningDate,
                Salary = e.Salary,
                Address = e.Address,
                PhotoPath = e.PhotoPath
            })
            .ToListAsync();

        return new PagedEmployeeDto
        {
            TotalRecords = totalRecords,
            PageNumber = dto.PageNumber,
            PageSize = dto.PageSize,
            Data = employees
        };
    }
}
