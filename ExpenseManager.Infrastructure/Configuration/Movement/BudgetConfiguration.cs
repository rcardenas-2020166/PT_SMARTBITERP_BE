using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities.Movement;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseManager.Infrastructure.Configuration.Movement
{
    public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
    {
        public void Configure(EntityTypeBuilder<Budget> builder)
        {
            builder.ToTable("Budget");

            builder.HasKey(b => b.BudgetId);

            builder.Property(b => b.ExpenseTypeId)
                .IsRequired();

            builder.Property(b => b.Month)
                .IsRequired();

            builder.Property(b => b.Year)
                .IsRequired();

            builder.Property(b => b.BudgetAmount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(b => b.DateCreated)
                .HasColumnType("datetime")
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // Foreign key relationship
            builder.HasOne(b => b.ExpenseType)
                .WithMany()
                .HasForeignKey(b => b.ExpenseTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}


