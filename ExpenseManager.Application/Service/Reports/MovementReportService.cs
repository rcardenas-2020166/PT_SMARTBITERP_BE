using ExpenseManager.Application.DTO.Reports;
using ExpenseManager.Domain.Interfaces.Movement;

namespace ExpenseManager.Application.Service.Reports
{
    public class MovementReportService
    {
        private readonly IDepositRepository _depositRepository;
        private readonly IExpenseHeaderRepository _expenseHeaderRepository;

        public MovementReportService(
            IDepositRepository depositRepository,
            IExpenseHeaderRepository expenseHeaderRepository)
        {
            _depositRepository = depositRepository;
            _expenseHeaderRepository = expenseHeaderRepository;
        }

        public async Task<List<MovementReportDto>> GetMovementsReportAsync()
        {
            var deposits = await _depositRepository.GetAllAsync();
            var expenses = await _expenseHeaderRepository.GetAllAsync();

            var movements = new List<MovementReportDto>();

            foreach (var deposit in deposits)
            {
                movements.Add(new MovementReportDto
                {
                    Id = 0,
                    MovementType = "Depósito",
                    OriginalId = deposit.DepositId,
                    Date = deposit.DepositDate,
                    MonetaryFundId = deposit.MonetaryFundId,
                    MonetaryFundName = deposit.MonetaryFund?.MonetaryFundName ?? string.Empty,
                    MonetaryFundCode = deposit.MonetaryFund?.MonetaryFundCode ?? string.Empty,
                    Amount = deposit.Amount,
                    Observations = deposit.Observations,
                    DocumentType = null,
                    CommerceName = null,
                    HasOverdraft = null
                });
            }

            foreach (var expense in expenses.Where(e => e.State))
            {
                movements.Add(new MovementReportDto
                {
                    Id = 0,
                    MovementType = "Gasto",
                    OriginalId = expense.ExpenseHeaderId,
                    Date = expense.DateCreated,
                    MonetaryFundId = expense.MonetaryFundId,
                    MonetaryFundName = expense.MonetaryFund?.MonetaryFundName ?? string.Empty,
                    MonetaryFundCode = expense.MonetaryFund?.MonetaryFundCode ?? string.Empty,
                    Amount = expense.TotalAmount,
                    Observations = expense.Observations,
                    DocumentType = expense.DocumentType,
                    CommerceName = expense.CommerceName,
                    HasOverdraft = expense.HasOverdraft
                });
            }

            var sortedMovements = movements
                .OrderByDescending(m => m.Date)
                .ThenByDescending(m => m.OriginalId)
                .ToList();

            for (int i = 0; i < sortedMovements.Count; i++)
            {
                sortedMovements[i].Id = i + 1;
            }

            return sortedMovements;
        }
    }
}
