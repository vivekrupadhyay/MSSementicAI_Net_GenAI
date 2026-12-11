using AIPractise_exercise.Repositories;
using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace AIPractise_exercise.Plugins
{
    public class EmployeePlugin
    {
        private readonly IEmployeeRepository _repository;
        public EmployeePlugin(IEmployeeRepository repository)
        {
            _repository = repository;
        }
        [KernelFunction("GetEmployeeById")]
        [Description("Find employee details using employee id")]
        public async Task<string> GetEmployeeById([Description("Employee id")] int id)
        {
            var employee = await _repository.GetEmployeeById(id);

            if (employee == null)
            {
                return "Employee not found";
            }
            return $"""
                Employee Name:{employee.Name}
                Employee Designation:{employee.Designation}
                Employee Department: {employee.Department}
                Employee Salary:{employee.Salary}
                Employee Email:{employee.Email}
                """;
        }
        [KernelFunction("GetEmployeeByName")]
        [Description("Find employee details using employee name")]
        public async Task<string> GetEmployeeByName([Description("Employee name")] string name)
        {
            var employee = await _repository.GetEmployeeByName(name);

            if (employee == null)
                return "Employee not found.";

            return $"""
            Employee Name: {employee.Name}
            Department: {employee.Department}
            Salary: {employee.Salary}
            Email: {employee.Email}
            Designation: {employee.Designation}
            """;
        }

        [KernelFunction("GetEmployeesByDepartment")]
        [Description("Get employees belonging to a department")]
        public async Task<string> GetEmployeesByDepartment([Description("Department name")] string department)
        {
            var employees = await _repository.GetEmployeesByDepartment(department);

            if (employees.Count == 0)
                return "No employees found.";

            return string.Join("\n", employees.Select(e => $"{e.Name}, {e.Designation}, {e.Department}"));
        }

        [KernelFunction("GetHighestPaidEmployees")]
        [Description("Get the employees with the highest salary, sorted from highest to lowest. Use count = 1 for the single highest-paid employee.")]
        public async Task<string> GetHighestPaidEmployees([Description("How many employees to return")] int count = 1)
        {
            var employees = await _repository.GetTopEarners(Math.Clamp(count, 1, 50));
            return Format(employees);
        }

        [KernelFunction("GetLowestPaidEmployees")]
        [Description("Get the employees with the lowest salary, sorted from lowest to highest. Use count = 1 for the single lowest-paid employee.")]
        public async Task<string> GetLowestPaidEmployees([Description("How many employees to return")] int count = 1)
        {
            var employees = await _repository.GetLowestEarners(Math.Clamp(count, 1, 50));
            return Format(employees);
        }

        [KernelFunction("GetAllEmployees")]
        [Description("Get every employee with name, designation, department and salary. Use for counts, averages, totals or comparisons.")]
        public async Task<string> GetAllEmployees(
            [Description("Optional department name to filter by. Leave empty for all employees.")] string department = "")
        {
            var employees = string.IsNullOrWhiteSpace(department)
                ? await _repository.GetAllEmployees()
                : await _repository.GetEmployeesByDepartment(department);
            return Format(employees);
        }

        private static string Format(List<AIPractise_exercise.Models.Employee> employees) =>
            employees.Count == 0
                ? "No employees found."
                : string.Join("\n", employees.Select(e =>
                    $"{e.Name}, {e.Designation}, {e.Department}, Salary: {e.Salary}"));
    }
}
