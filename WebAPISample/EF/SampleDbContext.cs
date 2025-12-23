using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WebApiSample.Entities;
using WebAPISample.Entities;

namespace WebAPISample.EF
{
    public class SampleDbContext : DbContext
    {
        public SampleDbContext(DbContextOptions<SampleDbContext> options) : base(options)
        {
        }

        public DbSet<Sample> Samples { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
    }
}
