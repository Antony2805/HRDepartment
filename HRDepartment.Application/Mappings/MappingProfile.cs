using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using HRDepartment.Application.DTOs.Department;
using HRDepartment.Application.DTOs.Designation;
using HRDepartment.Application.DTOs.Employee;
using HRDepartment.Application.DTOs.User;
using HRDepartment.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HRDepartment.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Department, DepartmentDto>();

        CreateMap<CreateDepartmentDto, Department>();

        CreateMap<UpdateDepartmentDto, Department>();

        CreateMap<Designation, DesignationDto>();

        CreateMap<CreateDesignationDto, Designation>();

        CreateMap<UpdateDesignationDto, Designation>();

        CreateMap<Employee, EmployeeDto>()
    .ForMember(dest => dest.DepartmentName,
        opt => opt.MapFrom(src => src.Department!.DepartmentName))
    .ForMember(dest => dest.DesignationName,
        opt => opt.MapFrom(src => src.Designation!.DesignationName));

        CreateMap<CreateEmployeeDto, Employee>();

        CreateMap<UpdateEmployeeDto, Employee>();

        CreateMap<User, UserDto>();

        CreateMap<CreateUserDto, User>();

        CreateMap<UpdateUserDto, User>();
    }
}