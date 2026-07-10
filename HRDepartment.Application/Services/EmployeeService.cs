using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRDepartment.Application.DTOs.Employee;
using HRDepartment.Application.Interfaces;
using HRDepartment.Domain.Entities;
using HRDepartment.Persistence.Repositories.Interfaces;

namespace HRDepartment.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;
    private readonly IMapper _mapper;

    public EmployeeService(
        IEmployeeRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
    {
        var employees = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<EmployeeDto>>(employees);
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
            return null;

        return _mapper.Map<EmployeeDto>(employee);
    }

    public async Task CreateAsync(CreateEmployeeDto dto)
    {
        var employee = _mapper.Map<Employee>(dto);

        await _repository.AddAsync(employee);
    }

    public async Task UpdateAsync(UpdateEmployeeDto dto)
    {
        var employee = await _repository.GetByIdAsync(dto.EmployeeId);

        if (employee == null)
            return;

        _mapper.Map(dto, employee);

        await _repository.UpdateAsync(employee);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }

    public async Task UpdatePhotoAsync(
    int employeeId,
    string photoPath)
    {
        var employee =
            await _repository.GetByIdAsync(employeeId);

        if (employee == null)
            throw new Exception("Employee not found.");

        employee.PhotoPath = photoPath;

        await _repository.UpdateAsync(employee);
    }

    public async Task<PagedEmployeeDto> SearchAsync(EmployeeSearchDto dto)
    {
        return await _repository.SearchAsync(dto);
    }
}