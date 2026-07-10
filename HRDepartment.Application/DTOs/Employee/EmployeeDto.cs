using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRDepartment.Application.DTOs.Employee;

public class EmployeeDto
{
    public int EmployeeId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string? LastName { get; set; }

    public string Gender { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public int DepartmentId { get; set; }

    public string DepartmentName { get; set; } = string.Empty;

    public int DesignationId { get; set; }

    public string DesignationName { get; set; } = string.Empty;

    public DateTime JoiningDate { get; set; }

    public decimal Salary { get; set; }

    public string? Address { get; set; }

    public string? PhotoPath { get; set; }

    public bool IsActive { get; set; }
}
