using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRDepartment.Application.DTOs.Dashboard;

public class DashboardDto
{
    public int TotalEmployees { get; set; }

    public int ActiveEmployees { get; set; }

    public int InactiveEmployees { get; set; }

    public int TotalDepartments { get; set; }

    public int TotalDesignations { get; set; }

    public int MaleEmployees { get; set; }

    public int FemaleEmployees { get; set; }

    public int JoinedThisMonth { get; set; }
}