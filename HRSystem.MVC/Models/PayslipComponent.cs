using System.ComponentModel.DataAnnotations.Schema;

namespace HRSystem.MVC.Models
{
    [Table("payslipcomponents")]
    public class PayslipComponent
    {
        [Column("payslipid")]
        public int PayslipID { get; set; }

        [Column("componentid")]
        public int ComponentID { get; set; }

        [Column("amount")]
        public decimal Amount { get; set; }

        public Payslip? Payslip { get; set; }
        public SalaryComponent? Component { get; set; }
    }

   
}
