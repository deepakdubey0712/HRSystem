using Microsoft.AspNetCore.Mvc;
using HRSystem.WebAPI.Models;
using HRSystem.WebAPI.Services;

namespace HRSystem.WebAPI.Controllers
{
    [ApiController]
    [Route("api/roles")]
    public class RoleManagementController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleManagementController(IRoleService roleService)
        {
            _roleService = roleService;
        }



        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roles = await _roleService.GetAllAsync();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var RoleDTO = await _roleService.GetByIdAsync(id);
            if (RoleDTO == null) return NotFound();
            return Ok(RoleDTO);
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoleDTO RoleDTO)
        {
            await _roleService.CreateAsync(RoleDTO);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, RoleDTO RoleDTO)
        {
            await _roleService.UpdateAsync(id, RoleDTO);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _roleService.DeleteAsync(id);
            return Ok();
        }
    }
}