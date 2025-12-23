using AutoMapper;
using System.Collections;
using WebApiSample.Entities;
using WebApiSample.Interface.Repository;
using WebApiSample.Interface.Service;
using WebApiSample.Models;

namespace WebApiSample.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository repo;
        private readonly IMapper mapper;
        public DepartmentService(IDepartmentRepository repo, IMapper mapper)
        {
            this.repo = repo;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<Department>> GetAllAsync()
            => await repo.GetAllAsync();
        public async Task<Department> GetByIdAsync(int id)
            => await repo.GetByIDAsync(id);
        public async Task CreateAsync(CreateDepartmentRequest request)
        {
            var dept = mapper.Map<Department>(request);
            dept.CreatedAt = DateTime.Now;
            await repo.CreateAsync(dept);
            await repo.SaveChangeAsync();
        }
        public async Task UpdateAsync(int id, UpdateDepartmentRequest request)
        {
            var dept = await repo.GetByIDAsync(id);
            mapper.Map(request, dept);
            await repo.SaveChangeAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var dept = await repo.GetByIDAsync(id);
            repo.Delete(dept);
            await repo.SaveChangeAsync();
        }
    }
}
