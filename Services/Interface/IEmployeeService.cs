using Excercise.Modal;
using Microsoft.AspNetCore.JsonPatch;

namespace Excercise.Services.Interface
{
    public interface IEmployeeService
    {
        public Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        public Task<Employee> AddEmployeeAsync(Employee data);
        public Task<Employee> GetEmployeesAsync(int id);

        public Task<Employee> GetEmployeesTrackAsync(int id);
        public Task<EmployeeDTO> UpdateEmployeeAsync(int id, EmployeeDTO emp);

        public Task<EmployeeDTO> PatchEmployeAsync(Employee emp, EmployeeDTO patch);
    }
}
