using ManageEmployee.ViewModels;

namespace ManageEmployee.DAL.Interfaces
{
    public interface IEmployeesSalariesRepository
    {
        Task<IEnumerable<EmployeesSalaries>> GetAllEmployees(string input, string? args = null);
    }
}
