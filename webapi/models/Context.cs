using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using webapi.models.employees;
using webapi.models.sales;
using webapi.models.sales.purchasing;

namespace webapi.models
{
    public class Context:IdentityDbContext<applicationuser>
    {
        public DbSet<PurchasingOrder> purchasingOrders { get; set; }
        public DbSet<purchasingorderitems> purchasingorderitems { get; set; }
        public DbSet<SupplierInvoice> SuppliersInvoices { get; set; }
        public DbSet<SupplierPayment> SuppliersPayments { get; set; }
        public DbSet<Product> products { get; set; }
        public DbSet<Category> categories{ get; set; }
        public DbSet<Transection> transections { get; set; }
        public DbSet<LowStockAlert> lowStockAlerts { get; set; }
        public DbSet<salesorder> salesorders { get; set; }
        public DbSet<orderitems> orderitems { get; set; }
        public DbSet<customers> customers { get; set; }
        public DbSet<Employee> employees { get; set; }
        public DbSet<EmployeesPayRolly> employeesPayRollies { get; set; }
        public DbSet<employeeactions> employeesactions { get; set; }
        public DbSet<Payment> payment { get; set; }
        public DbSet<PurchasingOrder> costs { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public Context(DbContextOptions<Context> option) : base(option)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<orderitems>()
    .HasOne(o => o.product)
    .WithMany()
    .HasForeignKey(o => o.product_id)
    .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.category)
                .WithMany(c => c.products)
                .HasForeignKey(p => p.cat_id)
                .OnDelete(DeleteBehavior.Restrict);
            //   modelBuilder.Entity<salesorder>()
            //.HasOne(s => s.employee)
            //.WithMany() 
            //.HasForeignKey(s => s.saler_id)
            //.OnDelete(DeleteBehavior.Restrict);
            //  modelBuilder.Entity<EmployeesPayRolly>()
            //.HasOne(p => p.employee)
            //.WithMany(e => e.payRolly)
            //.HasForeignKey(p => p.employeeid)
            //.OnDelete(DeleteBehavior.Restrict);
            // modelBuilder.Entity<employeeactions>()
            //.HasOne(a => a.payRolly)
            //.WithMany(p => p.employeeactions)
            //.HasForeignKey(a => a.payRollyId)
            //.OnDelete(DeleteBehavior.Cascade);
            // علاقة Employee -> Payrolls
            modelBuilder.Entity<EmployeesPayRolly>()
                .HasOne(p => p.employee)
                .WithMany(e => e.payRolly)
                .HasForeignKey(p => p.employeeid)
                .OnDelete(DeleteBehavior.SetNull);

            // علاقة Payroll -> Actions
            modelBuilder.Entity<employeeactions>()
                .HasOne(a => a.payRolly)
                .WithMany(p => p.employeeactions)
                .HasForeignKey(a => a.payRollyId)
                .OnDelete(DeleteBehavior.Cascade); // هنا ينفع Cascade عادي

            // علاقة Employee -> SalesOrders
            modelBuilder.Entity<salesorder>()
                .HasOne(s => s.employee)
                .WithMany()
                .HasForeignKey(s => s.saler_id)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Product>().HasOne(p => p.category)
        .WithMany(c => c.products)
        .HasForeignKey(p => p.cat_id)
        .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Product>()
    .Property(p => p.price)
    .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Transection>()
                .Property(t => t.totalamount)
                .HasColumnType("decimal(18,2)");
            modelBuilder.Entity<customers>().
                Property(c => c.totalpay).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<salesorder>()
                .Property(s => s.totalamount)
                .HasColumnType("decimal(18,2)");

        }

    }
}
