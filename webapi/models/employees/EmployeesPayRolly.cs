using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using webapi.models.sales;

namespace webapi.models.employees
{
    public class EmployeesPayRolly
    {
        [Key]
        public int id { get; set; }
        [ForeignKey("employee")]
        public int? employeeid { get; set; }
        public Employee? employee {  get; set; }
        public string FullName { get; set; }
        public string JobTitle { get; set; }
        public decimal BasicSalary { get; set; }
        public DateTime HireDate { get; set; } = DateTime.UtcNow;
        public int month { get; set; } 
        public int year { get; set; }
        public decimal target { get; set; }
        public decimal? bonus { get; set; }
        public decimal? discount { get; set; }
        public decimal? salarypure { get; set; }
        public decimal totalsale { get; set; }
        public decimal comection { get; set; }
        public ICollection<employeeactions> employeeactions { get; set; } = new List<employeeactions>();
        public ICollection<salesorder>? salesorders { get; set; } = new List<salesorder>();
    }
}
