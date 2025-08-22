using HRSystem.WebAPI.Data;
using HRSystem.WebAPI.Repositories;
using HRSystem.WebAPI.Models;
using Microsoft.EntityFrameworkCore;
using HRSystem.WebAPI.DTOs;





public class PayslipRepository : IPayslipRepository
{
    private readonly AppDbContext _context;

    public PayslipRepository(AppDbContext context)
    {
        _context = context;
    }

    // public async Task<Payslip?> GeneratePayslipAsync(PayslipDTO dto)
    // {
    //     var payslip = new Payslip
    //     {
    //         EmployeeID = dto.EmployeeID,
    //         Month = dto.Month,
    //         Year = dto.Year,
    //         // TotalEarnings = dto.TotalEarnings,
    //         // TotalDeductions = dto.TotalDeductions,
    //         // NetPay = dto.NetPay
    //     };

    //     _context.Payslips.Add(payslip);
    //     await _context.SaveChangesAsync();
    //     return payslip;
    // }

    public async Task<PayslipResponseDTO?> GeneratePayslipAsync(PayslipDTO dto)
    {
        var payslipDate = new DateOnly(dto.Year, dto.Month, 1);

        var components = await _context.Set<PayslipComponentDTO>()
            .FromSqlRaw("SELECT * FROM public.generate_payslip({0}, {1}::date)", dto.EmployeeID, payslipDate)
            .ToListAsync();

        if (components == null || !components.Any())
            return null;

        var totalEarnings = components.Where(c => c.Type == "Earning").Sum(c => c.Value);
        var totalDeductions = components.Where(c => c.Type == "Deduction").Sum(c => c.Value);
        var netPay = totalEarnings - totalDeductions;

        var payslip = new Payslip
        {
            EmployeeID = dto.EmployeeID,
            Month = dto.Month,
            Year = dto.Year,
            PayslipDate = new DateTime(dto.Year, dto.Month, 1),
            TotalEarnings = totalEarnings,
            TotalDeductions = totalDeductions,
            NetPay = netPay
        };

        _context.Payslips.Add(payslip);
        await _context.SaveChangesAsync();

        var allComponents = await _context.SalaryComponents.ToListAsync();

        var validComponents = components.Select(c =>
        {
            var matchingComponent = allComponents.FirstOrDefault(sc => sc.ComponentName == c.Name);
            return matchingComponent == null ? null : new PayslipComponent
            {
                PayslipID = payslip.PayslipID,
                ComponentID = matchingComponent.ComponentID,
                Amount = c.Value
            };
        })
        .OfType<PayslipComponent>()
        .ToList();

        _context.PayslipComponents.AddRange(validComponents);
        await _context.SaveChangesAsync();


        // ✅ Fetch employee name
        var employee = await _context.Employees
            .Where(e => e.EmployeeID == dto.EmployeeID)
            .Select(e => new { e.Name })
            .FirstOrDefaultAsync(); 

        // ✅ Return DTO with employee name
        return new PayslipResponseDTO
        {
            PayslipID = payslip.PayslipID,
            EmployeeID = payslip.EmployeeID,
            EmployeeName = employee?.Name ?? "Unknown",
            Month = payslip.Month,
            Year = payslip.Year,
            PayslipDate = payslip.PayslipDate,
            TotalEarnings = payslip.TotalEarnings,
            TotalDeductions = payslip.TotalDeductions,
            NetPay = payslip.NetPay,
            Components = components
        };

    }



    public async Task<Payslip?> GetPayslipAsync(int employeeId, int month, int year)
    {
        return await _context.Payslips.FirstOrDefaultAsync(p => p.EmployeeID == employeeId && p.Month == month && p.Year == year);
    }

    public async Task<IEnumerable<Payslip?>> GetAllPayslipsAsync()
    {
        return await _context.Payslips.ToListAsync();
    }
}
