using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRDepartment.Domain.Entities;
using HRDepartment.Persistence.Context;
using HRDepartment.Persistence.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRDepartment.Persistence.Repositories;

public class DesignationRepository : IDesignationRepository
{
    private readonly ApplicationDbContext _context;

    public DesignationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Designation>> GetAllAsync()
    {
        return await _context.Designations
            .Include(d => d.Department)
            .ToListAsync();
    }

    public async Task<Designation?> GetByIdAsync(int id)
    {
        return await _context.Designations
            .Include(d => d.Department)
            .FirstOrDefaultAsync(d => d.DesignationId == id);
    }

    public async Task AddAsync(Designation designation)
    {
        _context.Designations.Add(designation);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Designation designation)
    {
        _context.Designations.Update(designation);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var designation = await _context.Designations.FindAsync(id);

        if (designation != null)
        {
            _context.Designations.Remove(designation);
            await _context.SaveChangesAsync();
        }
    }
}
