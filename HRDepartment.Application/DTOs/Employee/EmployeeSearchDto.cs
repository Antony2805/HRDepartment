using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRDepartment.Application.DTOs.Employee;

public class EmployeeSearchDto
{
    public string? Search { get; set; }

    public int? DepartmentId { get; set; }

    public int? DesignationId { get; set; }

    public string? Gender { get; set; }

    public bool? IsActive { get; set; }

    public string SortBy { get; set; } = "FirstName";

    public string SortOrder { get; set; } = "asc";

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
