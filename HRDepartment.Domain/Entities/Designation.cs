using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace HRDepartment.Domain.Entities;

public class Designation : BaseEntity
{
    [Key]
    public int DesignationId { get; set; }

    [Required]
    [MaxLength(20)]
    public string DesignationCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string DesignationName { get; set; } = string.Empty;

    public int DepartmentId { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public Department? Department { get; set; }

    public bool IsActive { get; set; }
}