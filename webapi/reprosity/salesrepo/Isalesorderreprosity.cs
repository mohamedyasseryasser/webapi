
using webapi.models;
using webapi.models.employees;
using webapi.models.sales;

namespace webapi.reprosity.salesrepo
{
    public interface ISalesOrderRepository
    {
        Task<IEnumerable<salesorder>> GetAllSalesOrdersAsync();
        Task<salesorder?> GetSalesOrderByIdAsync(int id);
        Task AddSalesOrder(salesorder order);
        Task AddOrderItemInOrder(orderitems item);
        Task AddOrderItems(List<orderitems> items);

        Task CreateCustomer(customers customer);
        Task<customers?> FindCustomerAsync(string phone);
        Task<List<customers>> GetAllCustomersAsync();
        Task<customers?> GetCustomerByIdAsync(int id);
        Task UpdateCustomer(customers customer);

        Task<IEnumerable<salesorder>> MonthSalesAsync(int year, int month);
        Task<IEnumerable<salesorder>> YearSalesAsync(int year);

        Task AddPayment(Payment payment);
        Task<IEnumerable<Payment>> GetPaymentByOrderIdAsync(int orderid);

        Task<decimal> TotalPayMonthAsync(List<salesorder> salesorders);

        Task<Employee?> GetEmployeeAsync(int? id);

        Task SaveChangesAsync();
    }
}
