using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiSample.Interface.Service;
using WebApiSample.Models;

namespace WebApiSample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService service;
        public DepartmentController(IDepartmentService service)
        {
            this.service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await service.GetAllAsync());
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
            => Ok(await service.GetByIdAsync(id));
        [HttpPost]
        public async Task<IActionResult> Create(CreateDepartmentRequest request)
        {
            await service.CreateAsync(request);
            return Ok(new { message = "Department created" });
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateDepartmentRequest request)
        {
            await service.UpdateAsync(id, request);
            return Ok(new { message = "Updated" });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await service.DeleteAsync(id);
            return Ok(new { message = "Deleted" });
        }
    }
}
