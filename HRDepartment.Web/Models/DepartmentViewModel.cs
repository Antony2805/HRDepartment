using System.ComponentModel.DataAnnotations;

namespace HRDepartment.Web.Models;

public class DepartmentViewModel
{
    public int DepartmentId { get; set; }

    [Required]
    public string DepartmentCode { get; set; } = string.Empty;

    [Required]
    public string DepartmentName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; }
}