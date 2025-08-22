using System.ComponentModel.DataAnnotations;

namespace HRSystem.MVC.DTO
{
    public class PayslipDTO
    {
        [Required]
        public int EmployeeID { get; set; }

        [Range(1, 12)]
        public int Month { get; set; }

        [Range(2000, 2100)]
        public int Year { get; set; }

        public string? Name { get; set; }
    }
}