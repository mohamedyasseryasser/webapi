using Microsoft.AspNetCore.Mvc;
using webapi.DTO.employeedto;
using webapi.models.employees;
using webapi.reprosity.employeerepo;
using webapi.Internal;
using webapi.models.sales;

namespace webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly Iemployeereprosity _employeeRepo;

        public EmployeeController(Iemployeereprosity employeeRepo)
        {
            _employeeRepo = employeeRepo;
        }

        /// <summary>
        /// Get all employees with basic info
        /// </summary>
        [HttpGet("getallemployee")]
        public async Task<IActionResult> GetAllEmployeeAsync()
        {
            try
            {
                var employees = await _employeeRepo.getemployee();
                var dto = employees.Select(item => new employeedto
                {
                    address = item.address,
                    salary = item.salary,
                    phone = item.phone,
                    fullname = item.fullname,
                }).ToList();
          
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return Problem($"Error while fetching employees: {ex.Message}");
            }
        }

        /// <summary>
        /// Get employee by Id
        /// </summary>
        [HttpGet("{id:int}/getbyid")]
        public async Task<IActionResult> GetEmployeeByIdAsync(int id)
        {
            try
            {
                var employee = await _employeeRepo.GetEmployeebyid(id);
                if (employee == null)
                    return NotFound($"Employee with Id {id} not found.");

                var dto = new employeedto
                {
                    address = employee.address,
                    salary = employee.salary,
                    fullname = employee.fullname,
                    phone = employee.phone,
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return Problem($"Error while fetching employee: {ex.Message}");
            }
        }

        /// <summary>
        /// Get employee by name
        /// </summary>
        [HttpGet("{name:alpha}/getbyname")]
        public async Task<IActionResult> GetByNameAsync(string name)
        {
            try
            {
                var employee = await _employeeRepo.getbyname(name);
                if (employee == null)
                    return NotFound($"Employee with name '{name}' not found.");

                var dto = new employeedto
                {
                    address = employee.address,
                    salary = employee.salary,
                    fullname = employee.fullname,
                    phone = employee.phone,
                   
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return Problem($"Error while fetching employee: {ex.Message}");
            }
        }

        /// <summary>
        /// Update employee info and payroll if exists
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployeeAsync(int id, [FromBody] employeedto dto)
        {
            try
            {
                var employee = await _employeeRepo.GetEmployeebyid(id);
                if (employee == null)
                    return NotFound($"Employee with Id {id} not found.");

                // Update employee main info
                employee.fullname = dto.fullname;
                employee.phone = dto.phone;
                employee.address = dto.address;
                employee.salary = dto.salary;
                
                // Update payroll for current month/year if exists
                int month = DateTime.UtcNow.Month;
                int year = DateTime.UtcNow.Year;

                var payroll = employee.payRolly.FirstOrDefault(p => p.month == month && p.year == year);
                if (payroll != null)
                {
                    payroll.BasicSalary = employee.salary;
                    payroll.salarypure = payroll.BasicSalary
                                         + payroll.comection
                                         + (payroll.bonus ?? 0)
                                         - (payroll.discount ?? 0);
                }

                await _employeeRepo.update(employee);
                await _employeeRepo.savechanges();

                var result = new employeedto
                {
                    fullname = employee.fullname,
                    phone = employee.phone,
                    address = employee.address,
                    salary = employee.salary,
                    target=payroll.target
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return Problem($"Error while updating employee: {ex.Message}");
            }
        }

        /// <summary>
        /// Add new employee with initial payroll
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddEmployeeAsync([FromBody] employeedto dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest("Invalid employee data");

                var employee = new Employee
                {
                    fullname = dto.fullname,
                    phone = dto.phone,
                    address = dto.address,
                    salary = dto.salary,
                };

                int month = DateTime.UtcNow.Month;
                int year = DateTime.UtcNow.Year;

                var payroll = new EmployeesPayRolly
                {
                    FullName = employee.fullname,
                    JobTitle = "saler",
                    BasicSalary = employee.salary,
                    month = month,
                    year = year,
                    totalsale = 0,
                    comection = 0,
                    salarypure = employee.salary,
                    salesorders = new List<salesorder>(),
                    bonus = 0,
                    discount = 0,
                    HireDate = DateTime.UtcNow,
                    employeeactions = new List<employeeactions>(),
                    target = dto.target
                };

                employee.payRolly.Add(payroll);

                await _employeeRepo.addemployee(employee);
                await _employeeRepo.savechanges();

                var result = new employeedto
                {
                    fullname = employee.fullname,
                    phone = employee.phone,
                    address = employee.address,
                    salary = employee.salary,
                    target = payroll.target
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return Problem($"Error while adding employee: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete employee by Id
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployeeAsync(int id)
        {
            try
            {
                var employee = await _employeeRepo.GetEmployeebyid(id);
                if (employee == null)
                    return NotFound($"Employee with Id {id} not found.");

                await _employeeRepo.remove(employee);
                await _employeeRepo.savechanges();

                return Ok($"{employee.fullname} removed successfully.");
            }
            catch (Exception ex)
            {
                return Problem($"Error while deleting employee: {ex.Message}");
            }
        }

        /// <summary>
        /// Add action (bonus/discount) for employee payroll
        /// </summary>
        [HttpPost("adddeduction")]
        public async Task<IActionResult> AddActionForEmployeeAsync(addactionforemployeedto dto)
        {
            try
            {
                var employee = await _employeeRepo.GetEmployeebyid(dto.employeeid);
                if (employee == null)
                    return NotFound("Employee not found.");

                var payroll = await _employeeRepo.getEmployeesPayRollybyid(dto.employeeid, dto.month, dto.year);
                if (payroll == null)
                    return NotFound("Payroll not found for this employee.");

                if (dto.type == employeeactionenum.discount)
                {
                    payroll.employeeactions.Add(new employeeactions
                    {
                        date = DateTime.UtcNow,
                        value = dto.value,
                        typeaction = employeeactionenum.discount,
                        payRollyId = payroll.id,
                    });

                    payroll.salarypure = (payroll.salarypure ?? 0) - dto.value;
                    payroll.discount = (payroll.discount ?? 0) + dto.value;
                }
                else if (dto.type == employeeactionenum.bounse)
                {
                    payroll.employeeactions.Add(new employeeactions
                    {
                        date = DateTime.UtcNow,
                        value = dto.value,
                        typeaction = employeeactionenum.bounse,
                        payRollyId = payroll.id,
                    });

                    payroll.salarypure = (payroll.salarypure ?? 0) + dto.value;
                    payroll.bonus = (payroll.bonus ?? 0) + dto.value;
                }

                await _employeeRepo.savechanges();
                return Ok(payroll.salarypure);
            }
            catch (Exception ex)
            {
                return Problem($"Error while adding action: {ex.Message}");
            }
        }

        /// <summary>
        /// Get all actions (bonus/discount) for employee by payroll Id
        /// </summary>
        [HttpGet("getemplloyeeactions")]
        public async Task<IActionResult> GetEmployeeActionsAsync(int id)
        {
            try
            {
                var actions = await _employeeRepo.getemployeeactions(id);
                if (actions == null || !actions.Any())
                    return NotFound("No actions found for this employee.");

                var dto = actions.Select(item => new employeeactionsresponsedto
                {
                    date = item.date,
                    type = item.typeaction,
                    value = item.value,
                }).ToList();

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return Problem($"Error while fetching actions: {ex.Message}");
            }
        }
    }
}
