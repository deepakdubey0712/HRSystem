using HRSystem.WebAPI.Models;
using HRSystem.WebAPI.DTOs;

public interface IPayslipService
{
    Task<PayslipResponseDTO?> GeneratePayslipAsync(PayslipDTO dto);
    Task<Payslip?> GetPayslipAsync(int employeeId, int month, int year);
    Task<IEnumerable<Payslip?>> GetAllPayslipsAsync();
}
