using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRDepartment.Application.DTOs.Designation;

namespace HRDepartment.Application.Interfaces;

public interface IDesignationService
{
    Task<IEnumerable<DesignationDto>> GetAllAsync();

    Task<DesignationDto?> GetByIdAsync(int id);

    Task CreateAsync(CreateDesignationDto dto);

    Task UpdateAsync(UpdateDesignationDto dto);

    Task DeleteAsync(int id);
}