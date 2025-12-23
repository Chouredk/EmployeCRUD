using System.ComponentModel.DataAnnotations;

namespace EmployeCRUD.Models
{
    public class Employee
    {

        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; }

        [Range(18, 100)]
        public int? Age { get; set; }

        [EmailAddress, StringLength(200)]
        public string Email { get; set; }

        [StringLength(100)]
        public string Department { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? Salary { get; set; }

        [DataType(DataType.Date)]
        public DateTime? JoinDate { get; set; }

    }
}
