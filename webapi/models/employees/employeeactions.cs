using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using webapi.Internal;
namespace webapi.models.employees
{
    public class employeeactions
    {
            [Key]
            public int id { get; set; }
            [ForeignKey("payRolly")]
            public int? payRollyId { get; set; }
            public EmployeesPayRolly? payRolly { get; set; }
            public decimal value { get; set; }
            public DateTime date { get; set; }
            public employeeactionenum typeaction { get; set; }
        }
    }
