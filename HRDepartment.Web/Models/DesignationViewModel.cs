using System.ComponentModel.DataAnnotations;

namespace HRDepartment.Web.Models;

public class DesignationViewModel
{
    public int DesignationId { get; set; }

    [Required]
    public string DesignationCode { get; set; } = string.Empty;

    [Required]
    public string DesignationName { get; set; } = string.Empty;

    [Required]
    public int DepartmentId { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }
}