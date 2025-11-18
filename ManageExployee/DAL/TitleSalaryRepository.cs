using Dapper;
using ManageEmployee.DAL.Interfaces;
using ManageEmployee.HelperClasses;
using ManageEmployee.ViewModels;

namespace ManageEmployee.DAL
{
    public class TitleSalaryRepository(IDBCallerRepository<TitleSalary> iDBCallerRepository) : ITitleSalaryRepository
    {
        public async Task<IEnumerable<TitleSalary>> GetAllEmployees(string input, string? args = null)
        {
            try
            {
                string spName = EmpConstants.SPName.GetAllEmployees;
                DynamicParameters parameters = new();
                parameters.Add("input", input);
                parameters.Add("args", args);

                IEnumerable<TitleSalary> titleSalaries = await iDBCallerRepository.AsyncQuery_GetModelList_SP(spName, parameters);

                return titleSalaries;
            }
            catch { throw; }
        }
    }
}
