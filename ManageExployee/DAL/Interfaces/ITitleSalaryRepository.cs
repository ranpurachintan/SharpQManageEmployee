using ManageEmployee.ViewModels;

namespace ManageEmployee.DAL.Interfaces
{
    public interface ITitleSalaryRepository
    {
        Task<IEnumerable<TitleSalary>> GetAllEmployees(string input, string? args = null);
    }
}
