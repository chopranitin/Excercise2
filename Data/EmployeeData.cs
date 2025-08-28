using Excercise.Modal;
using Microsoft.EntityFrameworkCore;
namespace Excercise.Data
{
    public class EmployeeData : DbContext
    {
        public EmployeeData(DbContextOptions<EmployeeData> options) : base(options)
        {

        }

        public DbSet<Employee> Employees { get; set; }

       
    }
    
    
}
