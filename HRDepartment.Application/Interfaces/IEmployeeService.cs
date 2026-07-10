using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRDepartment.Application.DTOs.Employee;

namespace HRDepartment.Application.Interfaces;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeDto>> GetAllAsync();

    Task<EmployeeDto?> GetByIdAsync(int id);

    Task CreateAsync(CreateEmployeeDto dto);

    Task UpdateAsync(UpdateEmployeeDto dto);

    Task DeleteAsync(int id);

    Task UpdatePhotoAsync(
    int employeeId,
    string photoPath);

    Task<PagedEmployeeDto> SearchAsync(EmployeeSearchDto dto);
}
