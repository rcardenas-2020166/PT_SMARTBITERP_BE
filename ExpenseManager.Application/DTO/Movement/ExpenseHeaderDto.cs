namespace ExpenseManager.Application.DTO.Movement
{
    public class ExpenseHeaderDto
    {
        public int ExpenseHeaderId { get; set; }
        public DateTime ExpenseDate { get; set; }
        public int MonetaryFundId { get; set; }
        public string MonetaryFundName { get; set; } = string.Empty;
        public string MonetaryFundCode { get; set; } = string.Empty;
        public char DocumentType { get; set; }
        public string CommerceName { get; set; } = string.Empty;
        public string? Observations { get; set; }
        public decimal TotalAmount { get; set; }
        public bool State { get; set; }
        public bool HasOverdraft { get; set; }
        public DateTime? DateCreated { get; set; }
        public List<ExpenseDetailDto> ExpenseDetails { get; set; } = new();
    }

    public class ExpenseDetailDto
    {
        public int ExpenseDetailId { get; set; }
        public int ExpenseHeaderId { get; set; }
        public int ExpenseTypeId { get; set; }
        public string ExpenseTypeName { get; set; } = string.Empty;
        public string ExpenseTypeCode { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class CreateExpenseDto
    {
        public DateTime ExpenseDate { get; set; }
        public int MonetaryFundId { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public string CommerceName { get; set; } = string.Empty;
        public string? Observations { get; set; }
        public List<CreateExpenseDetailDto> ExpenseDetails { get; set; } = new();
    }

    public class CreateExpenseDetailDto
    {
        public int ExpenseTypeId { get; set; }
        public decimal Amount { get; set; }
    }

    public class CreateExpenseResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool HasOverdraft { get; set; }
        public List<OverdraftItemDto> OverdraftItems { get; set; } = new();
        public ExpenseDataDto Data { get; set; } = new();
    }

    public class OverdraftItemDto
    {
        public int ExpenseTypeId { get; set; }
        public string ExpenseTypeName { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public decimal ExecutedBefore { get; set; }
        public decimal ExecutedAfter { get; set; }
        public decimal Excess { get; set; }
    }

    public class ExpenseDataDto
    {
        public int ExpenseHeaderId { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
