using ManageEmployee.Models;

namespace ManageEmployee.DAL.Interfaces
{
    public interface IEmployeeRepository
    {
        int AddEmployee(Employee newEmp);
        //Task<IEnumerable<Employee>> GetAllEmployees(string input, string? args = null);
    }
}
