using Microsoft.EntityFrameworkCore;

namespace OnlineAccountingSystem.Models
{
    public class AccountingContext : DbContext
    {
        public AccountingContext(DbContextOptions<AccountingContext> options) : base(options) { }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Account>()
                .HasIndex(a => a.Code)
                .IsUnique();
            modelBuilder.Entity<Account>().HasData(
                new Account { Id = 1, Code = "1000", Name = "Cash", Type = "Asset" },
                new Account { Id = 2, Code = "1010", Name = "Bank Account", Type = "Asset" },
                new Account { Id = 3, Code = "1100", Name = "Accounts Receivable", Type = "Asset" },
                new Account { Id = 4, Code = "1200", Name = "Inventory", Type = "Asset" },
                new Account { Id = 5, Code = "1300", Name = "Prepaid Expenses", Type = "Asset" },
                new Account { Id = 6, Code = "1500", Name = "Equipment", Type = "Asset" },
                new Account { Id = 7, Code = "2000", Name = "Accounts Payable", Type = "Liability" },
                new Account { Id = 8, Code = "2100", Name = "Accrued Expenses", Type = "Liability" },
                new Account { Id = 9, Code = "2200", Name = "Taxes Payable", Type = "Liability" },
                new Account { Id = 10, Code = "2300", Name = "Loan Payable", Type = "Liability" },
                new Account { Id = 11, Code = "3000", Name = "Common Stock", Type = "Equity" },
                new Account { Id = 12, Code = "3100", Name = "Retained Earnings", Type = "Equity" },
                new Account { Id = 13, Code = "4000", Name = "Sales Revenue", Type = "Revenue" },
                new Account { Id = 14, Code = "4100", Name = "Service Revenue", Type = "Revenue" },
                new Account { Id = 15, Code = "5000", Name = "Rent Expense", Type = "Expense" },
                new Account { Id = 16, Code = "5100", Name = "Utilities Expense", Type = "Expense" },
                new Account { Id = 17, Code = "5200", Name = "Salaries Expense", Type = "Expense" },
                new Account { Id = 18, Code = "5300", Name = "Office Supplies Expense", Type = "Expense" },
                new Account { Id = 19, Code = "5400", Name = "Depreciation Expense", Type = "Expense" },
                new Account { Id = 20, Code = "5500", Name = "Miscellaneous Expense", Type = "Expense" }
            );
        }
    }
}
