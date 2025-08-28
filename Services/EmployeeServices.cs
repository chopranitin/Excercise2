using Azure;
using Excercise.Data;
using Excercise.Modal;
using Excercise.Services.Interface;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace Excercise.Services
{
    public class EmployeeServices : IEmployeeService
    {
        private readonly EmployeeData _employeeContext;
        public EmployeeServices(EmployeeData employeeContext) { 
            _employeeContext = employeeContext;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            List<Employee> employees = await _employeeContext.Employees.AsNoTracking().ToListAsync();
            return employees;
        }

        public async Task<Employee> GetEmployeesAsync(int id)
        {
            var employee = await _employeeContext.Employees.AsNoTracking().FirstOrDefaultAsync(emp => emp.Id == id);
            return employee;
        }
        public async Task<Employee> GetEmployeesTrackAsync(int id)
        {
            var employee = await _employeeContext.Employees.Where(emp => emp.Id == id).FirstOrDefaultAsync();
            return employee;
        }
        public async Task<Employee> AddEmployeeAsync(Employee data)
        {
           try
            {
                _employeeContext.Employees.Add(data);
                await _employeeContext.SaveChangesAsync();
               
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return data;


        }

        public async Task<EmployeeDTO> UpdateEmployeeAsync(int id, EmployeeDTO data)
        {
            var employee = await _employeeContext.Employees.FirstOrDefaultAsync(emp => emp.Id == id);
            if(employee != null)
            {
                
                _employeeContext.Employees.Update((Employee)data);
                await _employeeContext.SaveChangesAsync();
            }
            return employee;
        }

        public async Task<EmployeeDTO> PatchEmployeAsync(Employee emp, EmployeeDTO patch)
        {
          
            foreach (var property in patch.GetType().GetProperties())
            {
                var value = property.GetValue(patch);
                if (value != null)
                {
                    var employeeProperty = emp.GetType().GetProperty(property.Name);
                    if (employeeProperty != null)
                    {
                        employeeProperty.SetValue(emp, value);
                    }
                }
            }          
                
            await _employeeContext.SaveChangesAsync();            
            return patch;
        }
    }
}
