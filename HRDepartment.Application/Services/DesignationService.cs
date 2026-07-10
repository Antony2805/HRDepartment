using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRDepartment.Application.DTOs.Designation;
using HRDepartment.Application.Interfaces;
using HRDepartment.Domain.Entities;
using HRDepartment.Persistence.Repositories.Interfaces;

namespace HRDepartment.Application.Services;

public class DesignationService : IDesignationService
{
    private readonly IDesignationRepository _repository;
    private readonly IMapper _mapper;

    public DesignationService(
        IDesignationRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DesignationDto>> GetAllAsync()
    {
        var designations = await _repository.GetAllAsync();

        return _mapper.Map<IEnumerable<DesignationDto>>(designations);
    }

    public async Task<DesignationDto?> GetByIdAsync(int id)
    {
        var designation = await _repository.GetByIdAsync(id);

        if (designation == null)
            return null;

        return _mapper.Map<DesignationDto>(designation);
    }

    public async Task CreateAsync(CreateDesignationDto dto)
    {
        var designation = _mapper.Map<Designation>(dto);

        await _repository.AddAsync(designation);
    }

    public async Task UpdateAsync(UpdateDesignationDto dto)
    {
        var designation = await _repository.GetByIdAsync(dto.DesignationId);

        if (designation == null)
            return;

        _mapper.Map(dto, designation);

        await _repository.UpdateAsync(designation);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
