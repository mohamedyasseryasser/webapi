using webapi.Internal;

namespace webapi.DTO.employeedto
{
    public class employeedto
    {
        public string fullname { get; set; }
        public string phone { get; set; }
        public string address { get; set; }
        public decimal salary { get; set; }
        public decimal target { get; set; }
    }
    public class addactionforemployeedto
    {
        public int employeeid { get; set; }
        public decimal value { get; set; }
        public DateTime date { get; set; } = DateTime.Now;
        public employeeactionenum type { get; set; }
        public int month { get; set; } = DateTime.UtcNow.Month;
        public int year { get; set; } = DateTime.UtcNow.Year;

    }
    public class employeeactionsresponsedto
    {
        public decimal value { get; set; }
        public DateTime date { get; set; }
        public employeeactionenum type { get; set; }
    }
}
