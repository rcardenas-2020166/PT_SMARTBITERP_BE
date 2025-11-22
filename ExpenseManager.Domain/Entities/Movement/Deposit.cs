using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseManager.Domain.Entities.Movement
{
    public class Deposit
    {
        public int DepositId { get; set; }
        public int MonetaryFundId { get; set; }
        
        [Column(TypeName = "datetime2(0)")]
        public DateTime DepositDate { get; set; } = DateTime.Now;
        
        public decimal Amount { get; set; }
        public string? Observations { get; set; }

        // Navigation property
        public virtual Maintenance.MonetaryFund MonetaryFund { get; set; } = null!;
    }
}
