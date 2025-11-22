namespace ExpenseManager.Application.DTO.Maintenance
{
    public class MonetaryFundDto
    {
        public int MonetaryFundId { get; set; }
        public string MonetaryFundCode { get; set; } = string.Empty;
        public string MonetaryFundName { get; set; } = string.Empty;
        public char MonetaryFundType { get; set; }
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; }
        public decimal InitialBalance { get; set; }
        public decimal CurrentBalance { get; set; }
        public string? MonetaryFundDescription { get; set; }
        public bool MonetaryFundState { get; set; }
        public DateTime? MonetaryFundDateCreated { get; set; }
        public DateTime? MonetaryFundDateModified { get; set; }
    }

    public class UpdateCreateMonetaryFundDto
    {
        public int MonetaryFundId { get; set; }
        public string MonetaryFundName { get; set; } = string.Empty;
        public char MonetaryFundType { get; set; }
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; }
        public decimal InitialBalance { get; set; }
        public decimal CurrentBalance { get; set; }
        public string? MonetaryFundDescription { get; set; }
        public bool MonetaryFundState { get; set; }
    }
}
