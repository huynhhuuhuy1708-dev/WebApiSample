using WebApiSample.Entities;
using WebApiSample.Models;

namespace WebApiSample.Interface.Service
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee> GetByIdAsync(int id);
        Task CreateAsync(CreateEmployeeRequest request);
        Task UpdateAsync(int id, UpdateEmployeeRequest request);
        Task DeleteAsync(int id);
    }
}
