using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace WebApiSample.Entities
{
    [Table("Employee")]
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string? FullName { get; set; }
        public DateTime BirthDate { get; set; }
        [Required]
        public int DepartmentId { get; set; }
    }
}
