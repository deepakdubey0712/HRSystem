using Microsoft.AspNetCore.Mvc;
using HRSystem.MVC.DTO;


[Route("[controller]")]

public class PayslipsController : Controller
{
    private readonly PayslipApiService _service;
    private readonly EmployeeService _employeeService;
    private readonly PdfGenerator _pdfGenerator;

    public PayslipsController(PayslipApiService service, EmployeeService employeeService, PdfGenerator pdfGenerator)
    {
        _service = service;
        _employeeService = employeeService;
        _pdfGenerator = pdfGenerator;

    }

    public async Task<IActionResult> Index()
    {
        var employees = await _employeeService.GetEmployeesWithSalaryAsync();
        ViewBag.Employees = employees;
        return View();
    }



    [HttpPost("GeneratePayslipAsync")]
    public async Task<IActionResult> GeneratePayslipAsync([FromBody] PayslipDTO dto)
    {
        var response = await _service.GeneratePayslipAsync(dto);
        return Json(new
        {
            message = "Payslip generated successfully.",
            payslip = response
        });

    }



    [HttpPost("ExportToPdf")]
    public async Task<IActionResult> ExportToPdf([FromBody] PayslipDTO dto)
    {
        var payslip = await _service.GeneratePayslipAsync(dto);
        if (payslip == null)
            return BadRequest("Payslip data is missing.");

        var pdfBytes = _pdfGenerator.GeneratePayslipPdf(payslip);

        return File(pdfBytes, "application/pdf", $"Payslip_{dto.EmployeeID}_{dto.Month}_{dto.Year}.pdf");
    }


}
