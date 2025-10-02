using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Threading.Tasks;
using webapi.DTO.purchasingdto;
using webapi.models;
using webapi.models.sales.purchasing;
using static webapi.reprosity.purchasing.PurchasingRepository;

namespace webapi.reprosity.purchasing
{
    public class PurchasingRepository : IPurchasingRepository
    {
        private readonly Context _context;
        public PurchasingRepository(Context context)
        {
            _context = context;
        }
        //supplier
        public async Task<IEnumerable<Supplier>> GetAllAsync()
        {
            return await _context.Suppliers
                .AsNoTracking()
                .ToListAsync();
        }
        public Supplier getbyid(int id)
        {
            var result = _context.Suppliers.FirstOrDefault(x => x.Id == id);
            return result;
        }
       
        public async Task<Supplier?> GetByIdAsync(int id)
        {
            return await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == id);
        }
        public async Task<Supplier> getsupplierdetails(int id)
        {
            var result = await _context.Suppliers.Include(s=>s.purchasingOrders).FirstOrDefaultAsync(x => x.Id == id);
            return result;
        }
        public async Task<SupplierInvoice> getorderinvoice(int orderid)
        {
            var result = await _context.SuppliersInvoices.Include(i=>i.PurchasingOrder).FirstOrDefaultAsync(i=>i.orderid==orderid);
            return result;
        }
        public async Task<List<purchasingorderitems>> getpurchasingorderitems(int orderid)
        {
            var result =await _context.purchasingorderitems.Where(i => i.order_id == orderid).ToListAsync();
            return result;
        }
        public async Task<Supplier?> AddAsync(SupplierDto dto)
        { 
            Supplier supplier = new Supplier {
                Name = dto.Name,
                Phone = dto.Phone,
                Invoices = new List<SupplierInvoice>(),
                purchasingOrders=new List<PurchasingOrder>()
            };
            await _context.Suppliers.AddAsync(supplier);
            return supplier;
        }
        public async Task UpdateAsync(SupplierDto dto,int id)
        {
            Supplier supplier = await _context.Suppliers.FirstOrDefaultAsync(s=>s.Id==id);
            if (supplier!=null)
            {
                supplier.Name = dto.Name;
                supplier.Phone = dto.Phone;
                _context.Suppliers.Update(supplier);
            }
        }
        public async Task DeleteAsync(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier != null)
            {
                _context.Suppliers.Remove(supplier);
            }
        }
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task createorder(PurchasingOrder purchasingOrder)
        {

            await _context.purchasingOrders.AddAsync(purchasingOrder);
        }
        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
         return   await _context.Database.BeginTransactionAsync();
        }
        //invoice
        public async Task addinvoice(SupplierInvoice Invoice)
        {
            await _context.SuppliersInvoices.AddAsync(Invoice);

        }
        public async Task<SupplierInvoice> GetSupplierInvoice(int id)
        {
            var exitinvoice = await _context.SuppliersInvoices.Include(i=>i.Supplier).Include(i=>i.Payments).FirstOrDefaultAsync(i=>i.Id==id);
            return exitinvoice;
        }
        //purchasingorder
        public async Task<PurchasingOrder> GetPurchasingOrderbyid(int id)
        {
            var result =await _context.purchasingOrders.FirstOrDefaultAsync(o=>o.id==id);
            return result;
        }
        //payment
        public async Task addpayment(SupplierPayment supplierPayment)
        {
            await _context.SuppliersPayments.AddAsync(supplierPayment);
        }
        public async Task<List<SupplierPayment>> getpayments(int invoiceid)
        {
            var result = await _context.SuppliersPayments.Where(i => i.SupplierInvoiceId == invoiceid).ToListAsync();
            return result;
        }
    }
}