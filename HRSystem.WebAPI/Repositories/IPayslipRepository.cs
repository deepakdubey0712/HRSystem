using HRSystem.WebAPI.Models;
using HRSystem.WebAPI.DTOs;

namespace HRSystem.WebAPI.Repositories
{
    public interface IPayslipRepository
    {

        Task<PayslipResponseDTO?> GeneratePayslipAsync(PayslipDTO dto);
        Task<IEnumerable<Payslip?>> GetAllPayslipsAsync();
        Task<Payslip?> GetPayslipAsync(int employeeId, int month, int year);
    }
}