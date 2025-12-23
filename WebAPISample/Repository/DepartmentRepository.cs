using WebApiSample.Entities;
using WebApiSample.Interface.Repository;
using WebAPISample.EF;
using WebAPISample.Infrastructure;

namespace WebApiSample.Repository
{
    public class DepartmentRepository : Repository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(SampleDbContext context) : base(context) { }
    }
}
