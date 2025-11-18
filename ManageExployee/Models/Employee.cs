using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ManageEmployee.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        [DisplayName("Name"), Required(ErrorMessage = "Please enter {0}.")]
        [MaxLength(100, ErrorMessage = "Maximum {1} characters are allowed.")]
        public string Name { get; set; } = null!;

        [DisplayName("SSN"), Required(ErrorMessage = "Please enter {0}.")]
        [RegularExpression(@"^\d{3}-\d{2}-\d{4}$", ErrorMessage = "SSN must be in the format XXX-XX-XXXX.")]
        public string SSN { get; set; } = null!;

        [DisplayName("Date of Birth"), Required(ErrorMessage = "Please enter {0}.")]
        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }

        [DisplayName("Address"), Required(ErrorMessage = "Please enter {0}.")]
        [MaxLength(200, ErrorMessage = "Maximum {1} characters are allowed.")]
        public string Address { get; set; } = null!;

        [DisplayName("City"), Required(ErrorMessage = "Please enter {0}.")]
        [MaxLength(50, ErrorMessage = "Maximum {1} characters are allowed.")]
        public string City { get; set; } = null!;

        [DisplayName("State"), Required(ErrorMessage = "Please enter {0}.")]
        [MaxLength(50, ErrorMessage = "Maximum {1} characters are allowed.")]
        public string State { get; set; } = null!;

        [DisplayName("Zip Code"), Required(ErrorMessage = "Please enter {0}.")]
        [RegularExpression(@"^\d{5}(-\d{4})?$", ErrorMessage = "Invalid Zip Code format.")]
        public string Zip { get; set; } = null!;

        [DisplayName("Phone Number"), Required(ErrorMessage = "Please enter {0}.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [MaxLength(15, ErrorMessage = "Maximum {1} characters are allowed.")]
        public string Phone { get; set; } = null!;

        [DisplayName("Join Date"), Required(ErrorMessage = "Please enter {0}.")]
        [DataType(DataType.Date)]
        public DateTime JoinDate { get; set; }

        [DisplayName("Exit Date")]
        [DataType(DataType.Date)]
        public DateTime? ExitDate { get; set; }

        public IEnumerable<EmployeeSalary> Salaries { get; set; } = [];
    }
}
