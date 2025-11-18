using ManageEmployee.DAL;
using ManageEmployee.DAL.Interfaces;
using ManageEmployee.HelperClasses;
using ManageEmployee.Models;
using ManageEmployee.ViewModels;
using Microsoft.Extensions.Configuration;

try
{
    if (args.Length == 0)
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  ManageEmployee.exe -list");
        Console.WriteLine("  ManageEmployee.exe -titles");
        Console.WriteLine("  ManageEmployee.exe -list \"Data Analyst\"");
        Console.WriteLine("  ManageEmployee.exe -list \"David Brown\"");
        Console.WriteLine("  ManageEmployee.exe -add");
        return;
    }

    IConfigurationRoot config = new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .Build();
    IEmployeeRepository iEmployeeRepository = new EmployeeRepository(new DBCallerRepository<Employee>(config));
    IEmployeesSalariesRepository iEmployeesSalariesRepository = new EmployeesSalariesRepository(new DBCallerRepository<EmployeesSalaries>(config));
    ITitleSalaryRepository iTitleSalaryRepository = new TitleSalaryRepository(new DBCallerRepository<TitleSalary>(config));

    string input = args[0].ToLower();

    switch (input)
    {
        case "-list":
            string? arguments = args.Length > 1 ? args[1] : null;

            List<EmployeesSalaries> employeesSalaries = (List<EmployeesSalaries>)await iEmployeesSalariesRepository.GetAllEmployees(input, arguments);
            employeesSalaries.ForEach(es => Console.WriteLine($"{es.Name} | {es.Title} | ${es.CurrentSalary}"));
            break;

        case "-titles":
            List<TitleSalary> titleSalaries = (List<TitleSalary>)await iTitleSalaryRepository.GetAllEmployees(input);
            titleSalaries.ForEach(ts => Console.WriteLine($"{ts.Title} | Minimum Salary($): {ts.MinSalary} | Maximum Salary($): {ts.MaxSalary}"));
            break;

        case "-add":
            AddEmployee(iEmployeeRepository);
            break;

        default:
            Console.WriteLine("Unknown command.");
            break;
    }
}
catch (Exception ex)
{
    Console.WriteLine("Exception Occurred:\r\n".Concat(ex.ToString()));
}
static void AddEmployee(IEmployeeRepository iEmployeeRepository)
{
    try
    {
        Employee newEmp = new();

        Console.WriteLine($"Enter {nameof(newEmp.Name)}: ");
        newEmp.Name = Console.ReadLine() ?? string.Empty;

        Console.WriteLine($"Enter {nameof(newEmp.SSN)} (format XXX-XX-XXXX): ");
        newEmp.SSN = Console.ReadLine() ?? string.Empty;

    EnterDOB:
        Console.WriteLine($"Enter {nameof(newEmp.DOB)} (yyyy-MM-dd): ");
        if (DateTime.TryParse(Console.ReadLine(), out DateTime dob))
            newEmp.DOB = dob;
        else
        {
            Console.WriteLine("Invalid date format. Please enter again.");
            goto EnterDOB;
        }

        Console.WriteLine($"Enter {nameof(newEmp.Address)}: ");
        newEmp.Address = Console.ReadLine() ?? string.Empty;

        Console.WriteLine($"Enter {nameof(newEmp.City)}: ");
        newEmp.City = Console.ReadLine() ?? string.Empty;

        Console.WriteLine($"Enter {nameof(newEmp.State)}: ");
        newEmp.State = Console.ReadLine() ?? string.Empty;

        Console.WriteLine($"Enter {nameof(newEmp.Zip)}: ");
        newEmp.Zip = Console.ReadLine() ?? string.Empty;

        Console.WriteLine($"Enter {nameof(newEmp.Phone)}: ");
        newEmp.Phone = Console.ReadLine() ?? string.Empty;

    EnterJoinDate:
        Console.WriteLine($"Enter {nameof(newEmp.JoinDate)} (yyyy-MM-dd): ");
        if (DateTime.TryParse(Console.ReadLine(), out DateTime joinDate))
            newEmp.JoinDate = joinDate;
        else
        {
            Console.WriteLine("Invalid date format. Please enter again.");
            goto EnterJoinDate;
        }

        Console.WriteLine();

        if (!EmpValidator.TryValidate(newEmp, out List<System.ComponentModel.DataAnnotations.ValidationResult>? results))
        {
            Console.WriteLine("Validation errors:");
            results.ForEach(error => Console.WriteLine($" - {error.ErrorMessage}"));
            Console.WriteLine();
            Console.WriteLine("Please re-enter employee details.\n");
            AddEmployee(iEmployeeRepository);
        }

        int empID = iEmployeeRepository.AddEmployee(newEmp);
        switch (empID)
        {
            case > 0:
                Console.WriteLine("Employee added successfully!");
                break;
            default:
                Console.WriteLine("Something went wrong! Employee could not be added.");
                break;
        }
    }
    catch { throw; }
}