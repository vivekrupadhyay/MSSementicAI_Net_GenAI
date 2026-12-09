using Microsoft.EntityFrameworkCore;
using AIPractise_exercise.Models;

namespace AIPractise_exercise.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees => Set<Employee>();
    }
}
