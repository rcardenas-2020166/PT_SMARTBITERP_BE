using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities.Maintenance;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseManager.Infrastructure.Configuration.Maintenance
{
    public class ExpenseTypeConfiguration : IEntityTypeConfiguration<ExpenseType>
    {
        public void Configure(EntityTypeBuilder<ExpenseType> builder)
        {
            builder.ToTable("ExpenseType");

            builder.HasKey(e => e.ExpenseTypeId);

            builder.Property(e => e.ExpenseTypeCode)
                .HasMaxLength(10)
                .IsRequired();

            builder.HasIndex(e => e.ExpenseTypeCode)
                .IsUnique();

            builder.Property(e => e.ExpenseTypeName)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(e => e.ExpenseTypeState)
                .HasDefaultValue(true);

            builder.Property(e => e.ExpenseTypeDateCreated)
                .HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSDATETIME()");

            builder.Property(e => e.ExpenseTypeDateModified)
                .HasColumnType("datetime2(0)")
                .IsRequired(false);
        }
    }
}
