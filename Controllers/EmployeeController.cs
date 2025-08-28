using Excercise.Modal;
using Excercise.Services;
using Excercise.Services.Interface;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Excercise.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeServices;
        public EmployeeController(IEmployeeService employeeServices)
        {
            _employeeServices = employeeServices;
        }
        // GET: api/<EmployeeController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var employees = await _employeeServices.GetAllEmployeesAsync();
            return Ok(employees);
        }

        // GET api/<EmployeeController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var employee = await _employeeServices.GetEmployeesAsync(id);
            if(employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        // POST api/<EmployeeController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Employee data)
        {
          
            if(ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            await _employeeServices.AddEmployeeAsync(data);
            return CreatedAtAction(nameof(Get), new { id = data.Id }, data);
        }

        // PUT api/<EmployeeController>/5
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, [FromBody] EmployeeDTO patch)
        {
            Employee employee = await _employeeServices.GetEmployeesTrackAsync(id);
            if(employee == null)
            {
                return NotFound();
            }
            
            await _employeeServices.PatchEmployeAsync(employee, patch);
            return CreatedAtAction(nameof(Get), new { id }, employee);
        }

        // DELETE api/<EmployeeController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
