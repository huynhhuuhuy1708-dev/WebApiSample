using System.ComponentModel.DataAnnotations;
namespace WebApiSample.Models
{
    public class CreateEmployeeRequest
    {
        [Required]
        public string? FullName { get; set; }
        public DateTime BirthDate { get; set; }
        [Required]
        public int DepartmentId { get; set; }
    }
}
