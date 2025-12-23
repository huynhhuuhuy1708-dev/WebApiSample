using System.ComponentModel.DataAnnotations;
namespace WebApiSample.Models
{
    public class UpdateEmployeeRequest
    {
        public string? FullName { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? DepartmentId { get; set; }
    }
}
