using Microsoft.AspNetCore.Mvc;
using WebApiSample.Interface.Service;
using WebApiSample.Models;
using WebAPISample.Interface.Service;
using WebAPISample.Models;

namespace WebAPISample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService service;

        public EmployeeController(IEmployeeService service)
        {
            this.service = service;
        }

        // GET: api/employee
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await service.GetAllAsync();
            return Ok(result);
        }

        // GET: api/employee/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await service.GetByIdAsync(id);
            if (result == null)
                return NotFound(new { message = $"Employee with id {id} not found" });

            return Ok(result);
        }

        // POST: api/employee
        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeRequest request)
        {
            await service.CreateAsync(request);
            return Ok(new { message = "Employee created successfully" });
        }

        // PUT: api/employee/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateEmployeeRequest request)
        {
            await service.UpdateAsync(id, request);
            return Ok(new { message = "Employee updated successfully" });
        }

        // DELETE: api/employee/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await service.DeleteAsync(id);
            return Ok(new { message = "Employee deleted successfully" });
        }
    }
}
