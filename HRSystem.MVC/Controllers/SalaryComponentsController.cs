
using HRSystem.MVC.Models;
using Microsoft.AspNetCore.Mvc;

public class SalaryComponentsController : Controller
{
    private readonly SalaryComponentApiService _service;

    public SalaryComponentsController(SalaryComponentApiService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var component = await _service.GetAllAsync();
        return Json(component);
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var component = await _service.GetByIdAsync(id);
        return Json(component);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SalaryComponent salarycomponent)
    {
        await _service.CreateAsync(salarycomponent);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] SalaryComponent salarycomponent)
    {
        await _service.UpdateAsync(salarycomponent);
        return Ok();
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok();
    }
}
