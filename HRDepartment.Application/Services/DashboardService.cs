using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRDepartment.Application.DTOs.Dashboard;
using HRDepartment.Application.Interfaces;
using HRDepartment.Persistence.Repositories.Interfaces;

namespace HRDepartment.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardService(IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        return await _dashboardRepository.GetDashboardAsync();
    }
}
