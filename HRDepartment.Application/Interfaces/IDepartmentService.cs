using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRDepartment.Application.DTOs.Department;

namespace HRDepartment.Application.Interfaces;

public interface IDepartmentService
{
    Task<IEnumerable<DepartmentDto>> GetAllAsync();

    Task<DepartmentDto?> GetByIdAsync(int id);

    Task CreateAsync(CreateDepartmentDto dto);

    Task UpdateAsync(UpdateDepartmentDto dto);

    Task DeleteAsync(int id);
}
