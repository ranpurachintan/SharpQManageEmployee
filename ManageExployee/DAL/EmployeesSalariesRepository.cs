using Dapper;
using ManageEmployee.DAL.Interfaces;
using ManageEmployee.HelperClasses;
using ManageEmployee.ViewModels;

namespace ManageEmployee.DAL
{
    internal class EmployeesSalariesRepository(IDBCallerRepository<EmployeesSalaries> iDBCallerRepository) : IEmployeesSalariesRepository
    {
        public async Task<IEnumerable<EmployeesSalaries>> GetAllEmployees(string input, string? args = null)
        {
            try
            {
                string spName = EmpConstants.SPName.GetAllEmployees;
                DynamicParameters parameters = new();
                parameters.Add("input", input);
                parameters.Add("args", args);

                IEnumerable<EmployeesSalaries> employeesSalaries = await iDBCallerRepository.AsyncQuery_GetModelList_SP(spName, parameters);

                return employeesSalaries;
            }
            catch { throw; }
        }
    }
}
