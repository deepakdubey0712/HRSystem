using HRSystem.WebAPI.Models;

namespace HRSystem.WebAPI.Services
{
    public interface IPayslipComponentService
    {
        Task<IEnumerable<PayslipComponent>> GetByPayslipIdAsync(int payslipId);
        Task AddAsync(PayslipComponentCreateDTO  dto);
        Task DeleteAsync(int payslipId, int componentId);
    }
}