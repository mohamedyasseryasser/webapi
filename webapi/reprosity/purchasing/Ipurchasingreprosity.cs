using Microsoft.EntityFrameworkCore.Storage;
using webapi.DTO.purchasingdto;
using webapi.models.sales.purchasing;

namespace webapi.reprosity.purchasing
{
    public interface IPurchasingRepository
    {
        Task<IEnumerable<Supplier>> GetAllAsync();
        Task<Supplier?> GetByIdAsync(int id);
        Task<Supplier?> AddAsync(SupplierDto dto);
        Task createorder(PurchasingOrder purchasingOrder);
        Supplier getbyid(int id);
        Task UpdateAsync(SupplierDto dto,int id);
        Task DeleteAsync(int id);
        Task<bool> SaveChangesAsync();
        Task addinvoice( SupplierInvoice Invoice);
        Task<PurchasingOrder> GetPurchasingOrderbyid(int id);
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task<SupplierInvoice> GetSupplierInvoice(int id);
        Task  addpayment(SupplierPayment supplierPayment);
        Task<Supplier> getsupplierdetails(int id);
        Task<SupplierInvoice> getorderinvoice(int orderid);
        Task<List<purchasingorderitems>> getpurchasingorderitems(int orderid);
        Task<List<SupplierPayment>> getpayments(int invoiceid);
    }

}
