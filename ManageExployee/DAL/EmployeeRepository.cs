using Dapper;
using ManageEmployee.DAL.Interfaces;
using ManageEmployee.HelperClasses;
using ManageEmployee.Models;
using System.Data;

namespace ManageEmployee.DAL
{
    public class EmployeeRepository(IDBCallerRepository<Employee> iDBCallerRepository) : IEmployeeRepository
    {
        public int AddEmployee(Employee newEmp)
        {
            try
            {
                string spName = EmpConstants.SPName.AddEmployee;

                DynamicParameters parameters = new();
                parameters.Add(nameof(newEmp.Name), newEmp.Name);
                parameters.Add(nameof(newEmp.SSN), newEmp.SSN);
                parameters.Add(nameof(newEmp.DOB), newEmp.DOB);
                parameters.Add(nameof(newEmp.Address), newEmp.Address);
                parameters.Add(nameof(newEmp.City), newEmp.City);
                parameters.Add(nameof(newEmp.State), newEmp.State);
                parameters.Add(nameof(newEmp.Zip), newEmp.Zip);
                parameters.Add(nameof(newEmp.Phone), newEmp.Phone);
                parameters.Add(nameof(newEmp.JoinDate), newEmp.JoinDate);
                parameters.Add(nameof(newEmp.EmployeeId), dbType: DbType.Int32, direction: ParameterDirection.Output);

                _ = iDBCallerRepository.Execute_SP(spName, parameters);

                return parameters.Get<int>(nameof(newEmp.EmployeeId));
            }
            catch { throw; }
        }

        //public async Task<IEnumerable<Employee>> GetAllEmployees(string input, string ? args = null)
        //{
        //    try
        //    {
        //        string spName = EmpConstants.SPName.GetAllEmployees;
        //        List<Type> modelTypes = [typeof(Employee), typeof(EmployeeSalary)];
        //        DynamicParameters parameters = new();
        //        parameters.Add("input", input);
        //        parameters.Add("args", args);

        //        List<IEnumerable<object>> resultObj = await iDBCallerRepository.AsyncQueryMultiple_GetModelList_SP(spName, modelTypes, parameters);
                
        //        IEnumerable<Employee> employees = resultObj.Count > 0 ? resultObj[0].Cast<Employee>().ToList() : [];
        //        IEnumerable<EmployeeSalary> employeeSalaris = resultObj.Count > 1 ? resultObj[1].Cast<EmployeeSalary>().ToList() : [];
        //        employees.ToList().ForEach(e => e.Salaries = employeeSalaris.Where(es => es.EmployeeId == e.EmployeeId));

        //        return employees;
        //    }
        //    catch { throw; }
        //}
    }
}
