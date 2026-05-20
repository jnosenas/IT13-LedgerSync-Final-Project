using Microsoft.EntityFrameworkCore;
using LedgerSync.Data.Models;

namespace LedgerSync.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<TransactionItem> TransactionItems { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<AccountsPayable> AccountsPayables { get; set; }
        public DbSet<PayablePayment> PayablePayments { get; set; }
        public DbSet<Reward> Rewards { get; set; }
        public DbSet<ProductMovement> ProductMovements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>()
                .HasOne(u => u.Store)
                .WithMany(s => s.Users)
                .HasForeignKey(u => u.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            // Store configuration
            modelBuilder.Entity<Store>()
                .HasMany(s => s.Users)
                .WithOne(u => u.Store)
                .HasForeignKey(u => u.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Store>()
                .HasMany(s => s.Products)
                .WithOne(p => p.Store)
                .HasForeignKey(p => p.StoreId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Store>()
                .HasMany(s => s.Transactions)
                .WithOne(t => t.Store)
                .HasForeignKey(t => t.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Store>()
                .HasMany(s => s.Shifts)
                .WithOne(sh => sh.Store)
                .HasForeignKey(sh => sh.StoreId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Store>()
                .HasMany(s => s.Expenses)
                .WithOne(e => e.Store)
                .HasForeignKey(e => e.StoreId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Store>()
                .HasMany(s => s.AccountsPayables)
                .WithOne(ap => ap.Store)
                .HasForeignKey(ap => ap.StoreId)
                .OnDelete(DeleteBehavior.Cascade);

            // Transaction configuration
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Cashier)
                .WithMany(u => u.Transactions)
                .HasForeignKey(t => t.CashierId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Customer)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Shift)
                .WithMany(sh => sh.Transactions)
                .HasForeignKey(t => t.ShiftId)
                .OnDelete(DeleteBehavior.SetNull);

            // TransactionItem configuration
            modelBuilder.Entity<TransactionItem>()
                .HasOne(ti => ti.Transaction)
                .WithMany(t => t.TransactionItems)
                .HasForeignKey(ti => ti.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TransactionItem>()
                .HasOne(ti => ti.Product)
                .WithMany(p => p.TransactionItems)
                .HasForeignKey(ti => ti.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Shift configuration
            modelBuilder.Entity<Shift>()
                .HasOne(sh => sh.Cashier)
                .WithMany(u => u.Shifts)
                .HasForeignKey(sh => sh.CashierId)
                .OnDelete(DeleteBehavior.Restrict);

            // Expense configuration
            modelBuilder.Entity<Expense>()
                .HasOne(e => e.Manager)
                .WithMany(u => u.Expenses)
                .HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // PayablePayment configuration
            modelBuilder.Entity<PayablePayment>()
                .HasOne(pp => pp.AccountsPayable)
                .WithMany(ap => ap.Payments)
                .HasForeignKey(pp => pp.PayableId)
                .OnDelete(DeleteBehavior.Cascade);

            // ProductMovement configuration
            modelBuilder.Entity<ProductMovement>()
                .HasOne(pm => pm.Product)
                .WithMany(p => p.ProductMovements)
                .HasForeignKey(pm => pm.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductMovement>()
                .HasOne(pm => pm.Store)
                .WithMany(s => s.ProductMovements)
                .HasForeignKey(pm => pm.StoreId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductMovement>()
                .HasOne(pm => pm.MovedByUser)
                .WithMany(u => u.ProductMovements)
                .HasForeignKey(pm => pm.MovedBy)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
