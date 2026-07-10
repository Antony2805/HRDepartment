using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRDepartment.Application.DTOs.Dashboard;
using HRDepartment.Persistence.Context;
using HRDepartment.Persistence.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRDepartment.Persistence.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly ApplicationDbContext _context;

    public DashboardRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var currentMonth = DateTime.Now.Month;
        var currentYear = DateTime.Now.Year;

        return new DashboardDto
        {
            TotalEmployees = await _context.Employees.CountAsync(),

            ActiveEmployees = await _context.Employees
                .CountAsync(x => x.IsActive),

            InactiveEmployees = await _context.Employees
                .CountAsync(x => !x.IsActive),

            TotalDepartments = await _context.Departments.CountAsync(),

            TotalDesignations = await _context.Designations.CountAsync(),

            MaleEmployees = await _context.Employees
                .CountAsync(x => x.Gender == "Male"),

            FemaleEmployees = await _context.Employees
                .CountAsync(x => x.Gender == "Female"),

            JoinedThisMonth = await _context.Employees
                .CountAsync(x =>
                    x.JoiningDate.Month == currentMonth &&
                    x.JoiningDate.Year == currentYear)
        };
    }
}
