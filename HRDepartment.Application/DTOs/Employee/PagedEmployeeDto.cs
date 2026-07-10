using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRDepartment.Application.DTOs.Employee;

public class PagedEmployeeDto
{
    public int TotalRecords { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public IEnumerable<EmployeeDto> Data { get; set; }
        = new List<EmployeeDto>();
}
