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
        [Description("Find employee details using employee name")]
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
    }
}
