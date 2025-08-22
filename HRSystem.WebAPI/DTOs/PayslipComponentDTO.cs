// using HRSystem.WebAPI.Models;
// public class PayslipComponentDTO
// {
//     public int PayslipID { get; set; }       // Required for linking to Payslip
//     public int ComponentID { get; set; }     // Required for linking to SalaryComponent
//     public decimal Amount { get; set; }      // Required for storing the value
//     public Payslip? Payslip { get; set; }
//     public SalaryComponent? Component { get; set; }
// }
public class PayslipComponentDTO
{
    public string Type { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Value { get; set; }
}
