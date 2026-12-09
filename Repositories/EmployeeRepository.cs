using Microsoft.EntityFrameworkCore;
using AIPractise_exercise.Data;
using AIPractise_exercise.Models;

namespace AIPractise_exercise.Repositories
{
    public class EmployeeRepository: IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;
        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Employee?> GetEmployeeById(int id)
        {
            return await _context.Employees.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);
        }
        public async Task<Employee?> GetEmployeeByName(string name)
        {
            return await _context.Employees.AsNoTracking().FirstOrDefaultAsync(x => x.Name == name);
        }
        public async Task<List<Employee>> GetEmployeesByDepartment(
            string department)
        {
            return await _context.Employees.AsNoTracking().Where(x => x.Department == department).ToListAsync();
        }
    }
}
