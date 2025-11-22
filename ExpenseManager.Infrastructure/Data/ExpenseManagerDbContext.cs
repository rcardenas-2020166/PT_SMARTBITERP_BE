using System.Reflection;
using ExpenseManager.Domain.Entities.Maintenance;
using ExpenseManager.Domain.Entities.Movement;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManager.Infrastructure.Data
{
    public class ExpenseManagerDbContext : DbContext
    {
        public ExpenseManagerDbContext(DbContextOptions<ExpenseManagerDbContext> options)
         : base(options) { }

        public DbSet<ExpenseType> ExpenseTypes => Set<ExpenseType>();
        public DbSet<MonetaryFund> MonetaryFunds => Set<MonetaryFund>();
        public DbSet<ExpenseHeader> ExpenseHeaders => Set<ExpenseHeader>();
        public DbSet<ExpenseDetail> ExpenseDetails => Set<ExpenseDetail>();
        public DbSet<Deposit> Deposits => Set<Deposit>();
        public DbSet<Budget> Budgets => Set<Budget>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
