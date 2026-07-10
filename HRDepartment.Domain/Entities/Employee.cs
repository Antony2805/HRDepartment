using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace HRDepartment.Domain.Entities;

public class Employee : BaseEntity
{
    [Key]
    public int EmployeeId { get; set; }

    [Required]
    [MaxLength(20)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? LastName { get; set; }

    [Required]
    [MaxLength(10)]
    public string Gender { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    public int DepartmentId { get; set; }

    public int DesignationId { get; set; }

    public DateTime JoiningDate { get; set; }

    public decimal Salary { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [MaxLength(300)]
    public string? PhotoPath { get; set; }

    public Department? Department { get; set; }

    public Designation? Designation { get; set; }
}
