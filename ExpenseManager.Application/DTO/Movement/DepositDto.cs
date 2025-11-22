namespace ExpenseManager.Application.DTO.Movement
{
    public class DepositDto
    {
        public int DepositId { get; set; }
        public int MonetaryFundId { get; set; }
        public string MonetaryFundName { get; set; } = string.Empty;
        public string MonetaryFundCode { get; set; } = string.Empty;
        public DateTime DepositDate { get; set; }
        public decimal Amount { get; set; }
        public string? Observations { get; set; }
    }

    public class CreateDepositDto
    {
        public int MonetaryFundId { get; set; }
        public decimal Amount { get; set; }
        public string? Observations { get; set; }
    }
}
