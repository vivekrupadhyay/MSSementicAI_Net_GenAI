using AIPractise_exercise.Models;

namespace AIPractise_exercise.Repositories
{
    public interface IEmployeeRepository
    {
        Task<Employee?> GetEmployeeById(int id);

        Task<Employee?> GetEmployeeByName(string name);

        Task<List<Employee>> GetEmployeesByDepartment(
            string department);

        Task<List<Employee>> GetTopEarners(int count);

        Task<List<Employee>> GetLowestEarners(int count);

        Task<List<Employee>> GetAllEmployees();
    }
}
