using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ManageEmployee.Models
{
    public class EmployeeSalary
    {
        public int SalaryId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [DisplayName("Title"), Required(ErrorMessage = "Please enter {0}.")]
        [MaxLength(50, ErrorMessage = "Maximum {1} characters are allowed.")]
        public string Title { get; set; } = null!;

        [DisplayName("Salary Amount"), Required(ErrorMessage = "Please enter {0}.")]
        [Range(0, double.MaxValue, ErrorMessage = "{0} must be a positive number.")]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        [DisplayName("From Date"), Required(ErrorMessage = "Please enter {0}.")]
        [DataType(DataType.Date)]
        public DateTime FromDate { get; set; }

        [DisplayName("To Date")]
        [DataType(DataType.Date)]
        public DateTime? ToDate { get; set; }

        public Employee? Employee { get; set; }
    }
}
