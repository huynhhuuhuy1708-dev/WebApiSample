using AutoMapper;
using WebApiSample.Entities;
using WebApiSample.Interface.Repository;
using WebApiSample.Interface.Service;
using WebApiSample.Models;

namespace WebApiSample.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository repo;
        private readonly IMapper mapper;
        public EmployeeService(IEmployeeRepository repo, IMapper mapper)
        {
            this.repo = repo;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<Employee>> GetAllAsync()
            => await repo.GetAllAsync();
        public async Task<Employee> GetByIdAsync(int id)
            => await repo.GetByIDAsync(id);
        public async Task CreateAsync(CreateEmployeeRequest request)
        {
            var emp = mapper.Map<Employee>(request);
            await repo.CreateAsync(emp);
            await repo.SaveChangeAsync();
        }
        public async Task UpdateAsync(int id, UpdateEmployeeRequest request)
        {
            var emp = await repo.GetByIDAsync(id);
            mapper.Map(request, emp);
            await repo.SaveChangeAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var emp = await repo.GetByIDAsync(id);
            repo.Delete(emp);
            await repo.SaveChangeAsync();
        }
    }
}
