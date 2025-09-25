using System.ComponentModel.DataAnnotations;
using webapi.models.sales;

namespace webapi.models.employees
{
    public class Employee
    {
        [Key]
        public int id { get; set; }
        public string fullname { get; set; }
        public string phone { get; set; }
        public string address { get; set; }
        public decimal salary { get; set; }
        public DateTime joindate {  get; set; }
      public ICollection<EmployeesPayRolly> payRolly { get; set; } = new List<EmployeesPayRolly>();
    }
}
