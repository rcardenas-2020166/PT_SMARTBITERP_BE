using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities.Movement;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseManager.Infrastructure.Configuration.Movement
{
    public class ExpenseDetailConfiguration : IEntityTypeConfiguration<ExpenseDetail>
    {
        public void Configure(EntityTypeBuilder<ExpenseDetail> builder)
        {
            builder.ToTable("ExpenseDetail");

            builder.HasKey(e => e.ExpenseDetailId);

            builder.Property(e => e.ExpenseHeaderId)
                .IsRequired();

            builder.Property(e => e.ExpenseTypeId)
                .IsRequired();

            builder.Property(e => e.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasOne(d => d.ExpenseHeader)
                .WithMany(h => h.ExpenseDetails)
                .HasForeignKey(d => d.ExpenseHeaderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(d => d.ExpenseType)
                .WithMany()
                .HasForeignKey(d => d.ExpenseTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
