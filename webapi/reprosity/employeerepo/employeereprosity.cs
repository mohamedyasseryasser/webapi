using Microsoft.EntityFrameworkCore;
using webapi.models;
using webapi.models.employees;

namespace webapi.reprosity.employeerepo
{
    public class employeereprosity : Iemployeereprosity
    {
        public Context Context { get; }

        public employeereprosity(Context context)
        {
            Context = context;
        }

        public async Task addemployee(Employee employee)
        {
            await Context.employees.AddAsync(employee);
        }

        public async Task<Employee?> getbyname(string name)
        {
            return await Context.employees.FirstOrDefaultAsync(e => e.fullname.Contains(name));
        }

        public async Task<IEnumerable<Employee>> getemployee()
        {
            return await Context.employees.AsNoTracking().ToListAsync();
        }

        public Task update(Employee employee)
        {
            Context.employees.Update(employee);
            return Task.CompletedTask;
        }

        public async Task<EmployeesPayRolly?> getEmployeesPayRollybyid(int id, int month, int year)
        {
            return await Context.employeesPayRollies
                .Include(e => e.salesorders)
                .Include(e => e.employeeactions)
                .FirstOrDefaultAsync(e => e.id == id && e.month == month && e.year == year);
        }

        public async Task<Employee?> GetEmployeebyid(int id)
        {
            return await Context.employees
                .Include(e => e.payRolly)
                .FirstOrDefaultAsync(e => e.id == id);
        }

        public Task remove(Employee employee)
        {
            Context.employees.Remove(employee);
            return Task.CompletedTask;
        }

        public async Task addaction(employeeactions employeeactions)
        {
            await Context.employeesactions.AddAsync(employeeactions);
        }

        public async Task<IEnumerable<employeeactions>> getemployeeactions(int id)
        {
            return await Context.employeesactions.Where(e => e.payRollyId == id).ToListAsync();
        }

        public async Task savechanges()
        {
            await Context.SaveChangesAsync();
        }
    }
}
