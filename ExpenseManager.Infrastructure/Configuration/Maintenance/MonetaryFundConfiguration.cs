using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities.Maintenance;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseManager.Infrastructure.Configuration.Maintenance
{
    public class MonetaryFundConfiguration : IEntityTypeConfiguration<MonetaryFund>
    {
        public void Configure(EntityTypeBuilder<MonetaryFund> builder)
        {
            builder.ToTable("MonetaryFund");

            builder.HasKey(m => m.MonetaryFundId);

            builder.Property(m => m.MonetaryFundCode)
                .HasMaxLength(10)
                .IsRequired();

            builder.HasIndex(m => m.MonetaryFundCode)
                .IsUnique();

            builder.Property(m => m.MonetaryFundName)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(m => m.MonetaryFundType)
                .HasMaxLength(1)
                .IsRequired();

            builder.HasCheckConstraint("CK_MonetaryFund_FundType", "MonetaryFundType IN ('B', 'C')");

            builder.Property(m => m.BankName)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(m => m.AccountNumber)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(m => m.InitialBalance)
                .HasColumnType("decimal(18,2)")
                .IsRequired()
                .HasDefaultValue(0.00m);

            builder.Property(m => m.CurrentBalance)
                .HasColumnType("decimal(18,2)")
                .IsRequired()
                .HasDefaultValue(0.00m);

            builder.Property(m => m.MonetaryFundDescription)
                .HasMaxLength(250)
                .IsRequired(false);

            builder.Property(m => m.MonetaryFundState)
                .HasDefaultValue(true);

            builder.Property(m => m.MonetaryFundDateCreated)
                .HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSDATETIME()");

            builder.Property(m => m.MonetaryFundDateModified)
                .HasColumnType("datetime2(0)")
                .IsRequired(false);
        }
    }
}
