using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseManager.Domain.Entities.Maintenance
{
    public class MonetaryFund
    {
        public int MonetaryFundId { get; set; }
        public string MonetaryFundCode { get; set; } = string.Empty;
        public string MonetaryFundName { get; set; } = string.Empty;
        public char MonetaryFundType { get; set; }
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; }
        public decimal InitialBalance { get; set; } = 0.00m;
        public decimal CurrentBalance { get; set; } = 0.00m;
        public string? MonetaryFundDescription { get; set; }
        public bool MonetaryFundState { get; set; } = true;

        [Column(TypeName = "datetime2(0)")]
        public DateTime MonetaryFundDateCreated { get; set; } = DateTime.Now;
        
        [Column(TypeName = "datetime2(0)")]
        public DateTime? MonetaryFundDateModified { get; set; }
    }
}
