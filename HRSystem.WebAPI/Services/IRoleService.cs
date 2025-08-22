using HRSystem.WebAPI.DTOs;

namespace HRSystem.WebAPI.Services
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDTO>> GetAllAsync();
        Task<RoleDTO?> GetByIdAsync(string id);
        Task CreateAsync(RoleDTO role);
        Task UpdateAsync(string id, RoleDTO role);
        Task DeleteAsync(string id);
    }
}
