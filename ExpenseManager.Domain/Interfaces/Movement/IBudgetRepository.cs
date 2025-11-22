using ExpenseManager.Domain.Entities.Movement;

namespace ExpenseManager.Domain.Interfaces.Movement
{
    public interface IBudgetRepository
    {
        Task<IEnumerable<Budget>> GetAllAsync();
        Task<Budget?> GetByIdAsync(int id);
        Task<Budget> AddAsync(Budget entity);
        Task<IEnumerable<Budget>> AddRangeAsync(IEnumerable<Budget> entities);
        Task<BudgetReportData> GetBudgetReportDataAsync(int month, int year);
        Task<Dictionary<int, decimal>> GetBudgetsByMonthYearAsync(int month, int year);
        Task<Dictionary<int, decimal>> GetExecutedAmountsByMonthYearAsync(int month, int year, int? excludeExpenseHeaderId = null);
    }

    public class BudgetReportData
    {
        public List<ExpenseTypeInfo> ExpenseTypes { get; set; } = new();
        public List<BudgetInfo> Budgets { get; set; } = new();
        public List<ExecutedAmountInfo> ExecutedAmounts { get; set; } = new();
    }

    public class ExpenseTypeInfo
    {
        public int ExpenseTypeId { get; set; }
        public string ExpenseTypeCode { get; set; } = string.Empty;
        public string ExpenseTypeName { get; set; } = string.Empty;
    }

    public class BudgetInfo
    {
        public int ExpenseTypeId { get; set; }
        public decimal BudgetAmount { get; set; }
    }

    public class ExecutedAmountInfo
    {
        public int ExpenseTypeId { get; set; }
        public decimal ExecutedAmount { get; set; }
    }
}
