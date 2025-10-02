
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using webapi.models;
using webapi.models.employees;
using webapi.models.sales;

namespace webapi.reprosity.salesrepo
{
    public class SalesOrderRepository : ISalesOrderRepository
    {
        private readonly Context _context;

        public SalesOrderRepository(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<salesorder>> GetAllSalesOrdersAsync()
        {
            return await _context.salesorders.AsNoTracking().ToListAsync();
        }

        public async Task<Employee?> GetEmployeeAsync(int? id)
        {
            return await _context.employees
                .Include(e => e.payRolly)
                .FirstOrDefaultAsync(e => e.id == id);
        }

        public async Task<decimal> TotalPayMonthAsync(List<salesorder> salesorders)
        {
            return await Task.FromResult(salesorders.Sum(o => o.totalamount));
        }

        public async Task AddPayment(Payment payment)
        {
            await _context.payment.AddAsync(payment);
        }

        public async Task<IEnumerable<Payment>> GetPaymentByOrderIdAsync(int orderid)
        {
            return await _context.payment
                .Include(p => p.salesorder)
                .AsNoTracking()
                .Where(p => p.salesorder_id == orderid)
                .ToListAsync();
        }

        public async Task<salesorder?> GetSalesOrderByIdAsync(int id)
        {
            return await _context.salesorders
                .Include(o => o.orderitems)
                .ThenInclude(c => c.product)
                .FirstOrDefaultAsync(o => o.id == id);
        }

        public async Task<customers?> GetCustomerByIdAsync(int id)
        {
            return await _context.customers
                .Include(c => c.salesorders)
                .FirstOrDefaultAsync(c => c.id == id);
        }

        public async Task AddSalesOrder(salesorder order)
        {
            await _context.salesorders.AddAsync(order);
        }

        public async Task CreateCustomer(customers customer)
        {
            await _context.customers.AddAsync(customer);
        }

        public async Task AddOrderItemInOrder(orderitems item)
        {
            await _context.orderitems.AddAsync(item);
        }

        public async Task<IEnumerable<salesorder>> MonthSalesAsync(int year, int month)
        {
            var startdate = new DateTime(year, month, 1);
            var enddate = startdate.AddMonths(1);

            return await _context.salesorders
                .AsNoTracking()
                .Where(o => o.date >= startdate && o.date < enddate)
                .ToListAsync();
        }

        public async Task<IEnumerable<salesorder>> YearSalesAsync(int year)
        {
            var start = new DateTime(year, 1, 1);
            var end = start.AddYears(1);

            return await _context.salesorders
                .AsNoTracking()
                .Where(o => o.date >= start && o.date < end)
                .ToListAsync();
        }

        public async Task AddOrderItems(List<orderitems> items)
        {
            await _context.orderitems.AddRangeAsync(items);
        }

        public async Task<List<customers>> GetAllCustomersAsync()
        {
            return await _context.customers
                .Include(c => c.salesorders)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task UpdateCustomer(customers customer)
        {
            _context.customers.Update(customer);
            await Task.CompletedTask;
        }

        public async Task<customers?> FindCustomerAsync(string phone)
        {
            return await _context.customers.FirstOrDefaultAsync(c => c.phone == phone);
        }
        //public async Task<IEnumerable<Product>> getsomeofproducts(List<int?> ids)
        //{
          //  var result = await _context.products.Where(p=>ids.Contains(p.id)).ToListAsync();
            //return result;  
        //}
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
