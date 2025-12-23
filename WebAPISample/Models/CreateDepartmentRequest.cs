using System.ComponentModel.DataAnnotations;

namespace WebApiSample.Models
{
    public class CreateDepartmentRequest
    {
        [Required]
        [StringLength(100)]
        public string? Name { get; set; }
    }
}
