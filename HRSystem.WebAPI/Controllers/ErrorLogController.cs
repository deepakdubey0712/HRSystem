using Microsoft.AspNetCore.Mvc;
using HRSystem.WebAPI.Data;
using HRSystem.WebAPI.Models;

[ApiController]
[Route("api/[controller]")]
public class ErrorLogController : ControllerBase
{
    private readonly AppDbContext _context;

    public ErrorLogController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> PostError([FromBody] ErrorLog error)
    {
        if (error == null)
            return BadRequest();

        error.Timestamp = DateTime.UtcNow;
        _context.ErrorLogs.Add(error);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Error logged successfully." });
    }
}
