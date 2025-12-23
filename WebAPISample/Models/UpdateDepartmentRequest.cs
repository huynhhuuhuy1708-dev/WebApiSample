using System.ComponentModel.DataAnnotations;
namespace WebApiSample.Models
{
    public class UpdateDepartmentRequest
    {
        [StringLength(100)]
        public string? Name { get; set; }
    }
}
