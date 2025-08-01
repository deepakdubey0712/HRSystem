using HRSystem.WebAPI.Data;
using HRSystem.WebAPI.Models;
using HRSystem.WebAPI.Repositories;
using Microsoft.EntityFrameworkCore;

public class EmployeeGradeRepository : IEmployeeGradeRepository
{
    private readonly AppDbContext _context;

    public EmployeeGradeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EmployeeGrade>> GetAllAsync()
    {
        return await _context.EmployeeGrades
            .Include(eg => eg.Employee)
            .Include(eg => eg.Grade)
            .ToListAsync();
    }

    public async Task<EmployeeGrade?> GetByIdAsync(int id)
    {
        var employeeGrade = await _context.EmployeeGrades
            .Include(eg => eg.Employee)
            .Include(eg => eg.Grade)
            .FirstOrDefaultAsync(eg => eg.EmployeeGradeID == id);

        if (employeeGrade == null)
            throw new InvalidOperationException($"EmployeeGrade with id {id} not found.");

        return employeeGrade;
    }

    public async Task<EmployeeGrade> AddAsync(EmployeeGrade employeeGrade)
    {
        _context.EmployeeGrades.Add(employeeGrade);
        await _context.SaveChangesAsync();
        return employeeGrade;
    }

    public async Task<EmployeeGrade> UpdateAsync(EmployeeGrade employeeGrade)
    {
        _context.EmployeeGrades.Update(employeeGrade);
        await _context.SaveChangesAsync();
        return employeeGrade;
    }

    public async Task<EmployeeGrade> UpdateAsync(int id, EmployeeGrade employeeGrade)
    {
        var existingEmpGrade = await _context.EmployeeGrades.FindAsync(id);
        if (existingEmpGrade == null)
            throw new InvalidOperationException($"EmployeeGrade with id {id} not found.");

        existingEmpGrade.EmployeeID = employeeGrade.EmployeeID;
        existingEmpGrade.GradeID = employeeGrade.GradeID;
        existingEmpGrade.StartDate = employeeGrade.StartDate;
        existingEmpGrade.EndDate = employeeGrade.EndDate;

        await _context.SaveChangesAsync();
        return existingEmpGrade;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employeeGrade = await GetByIdAsync(id);
        if (employeeGrade == null) return false;

        _context.EmployeeGrades.Remove(employeeGrade);
        await _context.SaveChangesAsync();
        return true;
    }
}
