using WebApiSample.Entities;
using WebApiSample.Interface.Repository;
using WebAPISample.EF;
using WebAPISample.Infrastructure;

namespace WebApiSample.Repository
{
    public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(SampleDbContext context) : base(context) { }
    }
}
