using System.ComponentModel.DataAnnotations;

namespace HRDepartment.Application.DTOs.Designation;

public class DesignationDto
{
    public int DesignationId { get; set; }

    public string DesignationCode { get; set; } = string.Empty;

    public string DesignationName { get; set; } = string.Empty;

    public int DepartmentId { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }
}