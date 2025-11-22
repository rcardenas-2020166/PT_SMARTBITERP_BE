using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities.Movement;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseManager.Infrastructure.Configuration.Movement
{
    public class DepositConfiguration : IEntityTypeConfiguration<Deposit>
    {
        public void Configure(EntityTypeBuilder<Deposit> builder)
        {
            builder.ToTable("Deposit");

            builder.HasKey(d => d.DepositId);

            builder.Property(d => d.MonetaryFundId)
                .IsRequired();

            builder.Property(d => d.DepositDate)
                .HasColumnType("datetime2(0)")
                .IsRequired()
                .HasDefaultValueSql("SYSDATETIME()");

            builder.Property(d => d.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(d => d.Observations)
                .HasMaxLength(300)
                .IsRequired(false);

            // Foreign key relationship
            builder.HasOne(d => d.MonetaryFund)
                .WithMany()
                .HasForeignKey(d => d.MonetaryFundId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
