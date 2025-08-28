using System.ComponentModel.DataAnnotations;

namespace Excercise.Modal
{
    public class Employee : EmployeeDTO
    {
        public int Id { get; set; }       
       
    }

    public class EmployeeDTO
    {
        public string? Name { get; set; }
        
        public string ?Position { get; set; }
        public string? Department { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public decimal? Salary { get; set; }
    }
}
