using webapi.models.employees;

namespace webapi.reprosity.employeerepo
{
    public interface Iemployeereprosity
    {
        Task addemployee(Employee employee);
        Task<IEnumerable<Employee>> getemployee();
        Task update(Employee employee);
        Task<Employee?> GetEmployeebyid(int id);
        Task<Employee?> getbyname(string name);
        Task remove(Employee employee);
        Task addaction(employeeactions employeeactions);
        Task<IEnumerable<employeeactions>> getemployeeactions(int id);
        Task<EmployeesPayRolly?> getEmployeesPayRollybyid(int id, int month, int year);
        Task savechanges();
    }
}
