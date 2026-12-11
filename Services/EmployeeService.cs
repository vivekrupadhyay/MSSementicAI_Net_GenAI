using AIPractise_exercise.Models;
using AIPractise_exercise.Repositories;

namespace AIPractise_exercise.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository repository;
        public EmployeeService(IEmployeeRepository _repository)
        {
            repository = _repository;
        }
        public async Task<List<Employee>> GetAllEmployees()
        {
            return await repository.GetAllEmployees();
        }
    }
}
