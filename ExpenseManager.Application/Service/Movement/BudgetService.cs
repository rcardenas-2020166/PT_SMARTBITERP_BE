using ExpenseManager.Application.DTO.Movement;
using ExpenseManager.Domain.Entities.Movement;
using ExpenseManager.Domain.Interfaces.Movement;

namespace ExpenseManager.Application.Service.Movement
{
    public class BudgetService
    {
        private readonly IBudgetRepository _repository;

        public BudgetService(IBudgetRepository repo)
        {
            _repository = repo;
        }

        public async Task<BudgetResponseDto> GetBudgetReportAsync(int month, int year)
        {
            var reportData = await _repository.GetBudgetReportDataAsync(month, year);

            var items = new List<BudgetItemDto>();

            foreach (var expenseType in reportData.ExpenseTypes)
            {
                var budget = reportData.Budgets
                    .FirstOrDefault(b => b.ExpenseTypeId == expenseType.ExpenseTypeId);
                var budgetAmount = budget?.BudgetAmount ?? 0;

                var executed = reportData.ExecutedAmounts
                    .FirstOrDefault(e => e.ExpenseTypeId == expenseType.ExpenseTypeId);
                var executedAmount = executed?.ExecutedAmount ?? 0;

                var difference = budgetAmount - executedAmount;

                var percentage = budgetAmount == 0 
                    ? 0 
                    : (executedAmount / budgetAmount) * 100;

                items.Add(new BudgetItemDto
                {
                    ExpenseTypeId = expenseType.ExpenseTypeId,
                    ExpenseTypeCode = expenseType.ExpenseTypeCode,
                    ExpenseTypeName = expenseType.ExpenseTypeName,
                    BudgetAmount = budgetAmount,
                    ExecutedAmount = executedAmount,
                    Difference = difference,
                    PercentageExecuted = percentage
                });
            }

            return new BudgetResponseDto
            {
                Month = month,
                Year = year,
                Items = items
            };
        }

        public async Task<CreateBudgetDto> CreateAsync(CreateBudgetDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
            {
                throw new InvalidOperationException("Debe proporcionar al menos un item de presupuesto.");
            }

            var entities = dto.Items.Select(item => new Budget
            {
                ExpenseTypeId = item.ExpenseTypeId,
                Month = dto.Month,
                Year = dto.Year,
                BudgetAmount = item.BudgetAmount
            }).ToList();

            await _repository.AddRangeAsync(entities);

            return dto;
        }
    }
}
