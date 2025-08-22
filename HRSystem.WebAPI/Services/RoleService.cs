
using HRSystem.WebAPI.Repositories;

namespace HRSystem.WebAPI.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _repository;

        public RoleService(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<RoleDTO>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<RoleDTO?> GetByIdAsync(string id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task CreateAsync(RoleDTO RoleDTO)
        {
            await _repository.CreateAsync(RoleDTO);
        }

        public async Task UpdateAsync(string id, RoleDTO RoleDTO)
        {
            await _repository.UpdateAsync(id, RoleDTO);
        }

        public async Task DeleteAsync(string id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}