using HRSystem.MVC.Models;
using Microsoft.AspNetCore.Mvc;

public class GradesController : Controller
{
    private readonly GradeApiService _service;

    public GradesController(GradeApiService service)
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
        var grades = await _service.GetAllAsync();
        return Json(grades);
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var grade = await _service.GetByIdAsync(id);
        return Json(grade);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Grade grade)
    {
        await _service.CreateAsync(grade);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] Grade grade)
    {
        await _service.UpdateAsync(grade);
        return Ok();
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok();
    }

    // [HttpDelete]
    // public async Task<IActionResult> DeleteConfirmed(int id)
    // {
    //     await _service.DeleteAsync(id);
    //     return RedirectToAction(nameof(Index));
    // }
}
