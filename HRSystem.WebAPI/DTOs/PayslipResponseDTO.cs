
namespace HRSystem.WebAPI.DTOs
{

    public class PayslipResponseDTO
    {
        public int PayslipID { get; set; }
        public int EmployeeID { get; set; }
         public string EmployeeName { get; set; } = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }
        public DateTime PayslipDate { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetPay { get; set; }
        public List<PayslipComponentDTO>? Components { get; set; }
    }
}
