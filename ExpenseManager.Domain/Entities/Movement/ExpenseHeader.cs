using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseManager.Domain.Entities.Movement
{
    public class ExpenseHeader
    {
        public int ExpenseHeaderId { get; set; }
        public DateTime ExpenseDate { get; set; }
        public int MonetaryFundId { get; set; }
        public char DocumentType { get; set; }
        public string CommerceName { get; set; } = string.Empty;
        public string? Observations { get; set; }
        public decimal TotalAmount { get; set; }
        public bool State { get; set; } = true;
        public bool HasOverdraft { get; set; } = false;

        [Column(TypeName = "datetime2(0)")]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        public virtual Maintenance.MonetaryFund MonetaryFund { get; set; } = null!;
        public virtual ICollection<ExpenseDetail> ExpenseDetails { get; set; } = new List<ExpenseDetail>();
    }
}
