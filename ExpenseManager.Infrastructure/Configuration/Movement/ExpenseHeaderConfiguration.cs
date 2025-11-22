using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities.Movement;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseManager.Infrastructure.Configuration.Movement
{
    public class ExpenseHeaderConfiguration : IEntityTypeConfiguration<ExpenseHeader>
    {
        public void Configure(EntityTypeBuilder<ExpenseHeader> builder)
        {
            builder.ToTable("ExpenseHeader");

            builder.HasKey(e => e.ExpenseHeaderId);

            builder.Property(e => e.ExpenseDate)
                .HasColumnType("datetime2(0)")
                .IsRequired();

            builder.Property(e => e.MonetaryFundId)
                .IsRequired();

            builder.Property(e => e.DocumentType)
                .HasMaxLength(1)
                .IsRequired();

            builder.Property(e => e.CommerceName)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(e => e.Observations)
                .HasMaxLength(300)
                .IsRequired(false);

            builder.Property(e => e.TotalAmount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(e => e.State)
                .HasDefaultValue(true);

            builder.Property(e => e.HasOverdraft)
                .HasDefaultValue(false);

            builder.Property(e => e.DateCreated)
                .HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSDATETIME()");

            builder.HasOne(e => e.MonetaryFund)
                .WithMany()
                .HasForeignKey(e => e.MonetaryFundId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.ExpenseDetails)
                .WithOne(d => d.ExpenseHeader)
                .HasForeignKey(d => d.ExpenseHeaderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
