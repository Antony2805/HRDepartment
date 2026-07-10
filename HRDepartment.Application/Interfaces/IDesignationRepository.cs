using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRDepartment.Domain.Entities;

namespace HRDepartment.Persistence.Repositories.Interfaces;

public interface IDesignationRepository
{
    Task<IEnumerable<Designation>> GetAllAsync();

    Task<Designation?> GetByIdAsync(int id);

    Task AddAsync(Designation designation);

    Task UpdateAsync(Designation designation);

    Task DeleteAsync(int id);
}
