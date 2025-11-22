namespace ExpenseManager.Application.DTO.Movement
{
    public class BudgetDto
    {
        public int BudgetId { get; set; }
        public int ExpenseTypeId { get; set; }
        public string ExpenseTypeName { get; set; } = string.Empty;
        public string ExpenseTypeCode { get; set; } = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BudgetAmount { get; set; }
        public DateTime? DateCreated { get; set; }
    }

    public class CreateBudgetDto
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public List<CreateBudgetItemDto> Items { get; set; } = new();
    }

    public class CreateBudgetItemDto
    {
        public int ExpenseTypeId { get; set; }
        public decimal BudgetAmount { get; set; }
    }

    public class BudgetItemDto
    {
        public int ExpenseTypeId { get; set; }
        public string ExpenseTypeCode { get; set; } = string.Empty;
        public string ExpenseTypeName { get; set; } = string.Empty;
        public decimal BudgetAmount { get; set; }
        public decimal ExecutedAmount { get; set; }
        public decimal Difference { get; set; }
        public decimal PercentageExecuted { get; set; }
    }

    public class BudgetResponseDto
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public List<BudgetItemDto> Items { get; set; } = new();
    }
}
