using System.ComponentModel.DataAnnotations;

namespace HRDepartment.Web.Models;

public class EmployeeViewModel
{
    public int EmployeeId { get; set; }

    [Required]
    public string EmployeeCode { get; set; } = "";

    [Required]
    public string FirstName { get; set; } = "";

    public string? LastName { get; set; }

    [Required]
    public string Gender { get; set; } = "";

    public DateTime DateOfBirth { get; set; }

    [Required]
    public string Email { get; set; } = "";

    [Required]
    public string Phone { get; set; } = "";

    public int DepartmentId { get; set; }

    public int DesignationId { get; set; }

    public DateTime JoiningDate { get; set; }

    public decimal Salary { get; set; }

    public string? Address { get; set; }

    public string? PhotoPath { get; set; }

    // Add this
    public bool IsActive { get; set; }
}