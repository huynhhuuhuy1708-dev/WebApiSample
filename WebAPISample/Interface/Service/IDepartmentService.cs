using WebApiSample.Entities;
using WebApiSample.Models;

namespace WebApiSample.Interface.Service
{
    public interface IDepartmentService
    {
        Task<IEnumerable<Department>> GetAllAsync();
        Task<Department> GetByIdAsync(int id);
        Task CreateAsync(CreateDepartmentRequest request);
        Task UpdateAsync(int id, UpdateDepartmentRequest request);
        Task DeleteAsync(int id);
    }
}
