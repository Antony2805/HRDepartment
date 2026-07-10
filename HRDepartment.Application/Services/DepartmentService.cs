using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRDepartment.Application.DTOs.Department;
using HRDepartment.Application.Interfaces;
using HRDepartment.Domain.Entities;
using AutoMapper;

namespace HRDepartment.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repository;
    private readonly IMapper _mapper;

    public DepartmentService(
        IDepartmentRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
    {
        var departments = await _repository.GetAllAsync();

        return _mapper.Map<IEnumerable<DepartmentDto>>(departments);
    }

    public async Task<DepartmentDto?> GetByIdAsync(int id)
    {
        var department = await _repository.GetByIdAsync(id);

        if (department == null)
            return null;

        return _mapper.Map<DepartmentDto>(department);
    }

    public async Task CreateAsync(CreateDepartmentDto dto)
    {
        var department = _mapper.Map<Department>(dto);

        await _repository.AddAsync(department);
    }

    public async Task UpdateAsync(UpdateDepartmentDto dto)
    {
        var department = await _repository.GetByIdAsync(dto.DepartmentId);

        if (department == null)
            return;

        _mapper.Map(dto, department);

        await _repository.UpdateAsync(department);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}