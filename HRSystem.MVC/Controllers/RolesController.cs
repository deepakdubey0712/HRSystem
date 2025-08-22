using HRSystem.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[AllowAnonymous]

[Route("Roles")]

public class RolesController : Controller
{
    private readonly RoleApiService _service;

    public RolesController(RoleApiService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        return View();
    }



    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll()
    {
        var roles = await _service.GetAllAsync();
        return Json(roles);
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var role = await _service.GetByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }
        return Json(role);
    }

    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] RoleDTO role)
    {
        if (role == null)
        {
            return BadRequest();
        }

        var createdRole = await _service.CreateAsync(role);
        if (!createdRole)
        {
            return BadRequest("Role could not be created.");
        }
        return Ok("Role created successfully.");
    }

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] RoleDTO role)
    {
        if (role == null || role.Id != id)
        {
            return BadRequest();
        }

        var updatedRole = await _service.UpdateAsync(role);
        if (!updatedRole)
        {
            return NotFound();
        }
        return Json(updatedRole);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }

}