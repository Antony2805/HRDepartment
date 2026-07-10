using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace HRDepartment.Application.DTOs.Employee;

public class UpdateEmployeeDto
{
    [Required]
    public int EmployeeId { get; set; }

    [Required]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required]
    public string FirstName { get; set; } = string.Empty;

    public string? LastName { get; set; }

    [Required]
    public string Gender { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    [Required]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Phone { get; set; } = string.Empty;

    public int DepartmentId { get; set; }

    public int DesignationId { get; set; }

    public DateTime JoiningDate { get; set; }

    public decimal Salary { get; set; }

    public string? Address { get; set; }

    public string? PhotoPath { get; set; }

    public bool IsActive { get; set; }
}