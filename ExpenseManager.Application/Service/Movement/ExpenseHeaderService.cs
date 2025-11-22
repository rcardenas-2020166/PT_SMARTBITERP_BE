using ExpenseManager.Application.DTO.Movement;
using ExpenseManager.Domain.Entities.Movement;
using ExpenseManager.Domain.Interfaces.Movement;
using ExpenseManager.Domain.Interfaces.Maintenance;

namespace ExpenseManager.Application.Service.Movement
{
    public class ExpenseHeaderService
    {
        private readonly IExpenseHeaderRepository _repository;
        private readonly IMonetaryFundRepository _monetaryFundRepository;
        private readonly IBudgetRepository _budgetRepository;
        private readonly IExpenseTypeRepository _expenseTypeRepository;

        public ExpenseHeaderService(
            IExpenseHeaderRepository repo, 
            IMonetaryFundRepository monetaryFundRepository,
            IBudgetRepository budgetRepository,
            IExpenseTypeRepository expenseTypeRepository)
        {
            _repository = repo;
            _monetaryFundRepository = monetaryFundRepository;
            _budgetRepository = budgetRepository;
            _expenseTypeRepository = expenseTypeRepository;
        }

        public async Task<IEnumerable<ExpenseHeaderDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();

            return entities.Select(e => new ExpenseHeaderDto
            {
                ExpenseHeaderId = e.ExpenseHeaderId,
                ExpenseDate = e.ExpenseDate,
                MonetaryFundId = e.MonetaryFundId,
                MonetaryFundName = e.MonetaryFund?.MonetaryFundName ?? string.Empty,
                MonetaryFundCode = e.MonetaryFund?.MonetaryFundCode ?? string.Empty,
                DocumentType = e.DocumentType,
                CommerceName = e.CommerceName,
                Observations = e.Observations,
                TotalAmount = e.TotalAmount,
                State = e.State,
                HasOverdraft = e.HasOverdraft,
                DateCreated = e.DateCreated,
                ExpenseDetails = e.ExpenseDetails.Select(d => new ExpenseDetailDto
                {
                    ExpenseDetailId = d.ExpenseDetailId,
                    ExpenseHeaderId = d.ExpenseHeaderId,
                    ExpenseTypeId = d.ExpenseTypeId,
                    ExpenseTypeName = d.ExpenseType?.ExpenseTypeName ?? string.Empty,
                    ExpenseTypeCode = d.ExpenseType?.ExpenseTypeCode ?? string.Empty,
                    Amount = d.Amount
                }).ToList()
            });
        }

        public async Task<CreateExpenseResponseDto> CreateAsync(CreateExpenseDto dto)
        {
            var totalAmount = dto.ExpenseDetails.Sum(d => d.Amount);

            var monetaryFund = await _monetaryFundRepository.GetByIdAsync(dto.MonetaryFundId);

            if (monetaryFund == null)
            {
                throw new InvalidOperationException($"El fondo monetario con ID {dto.MonetaryFundId} no existe.");
            }

            if (!monetaryFund.MonetaryFundState)
            {
                throw new InvalidOperationException($"El fondo monetario '{monetaryFund.MonetaryFundName}' no está activo.");
            }

            if (totalAmount > monetaryFund.CurrentBalance)
            {
                throw new InvalidOperationException($"El fondo monetario '{monetaryFund.MonetaryFundName}' no tiene fondos suficientes.");
            }

            var documentType = !string.IsNullOrEmpty(dto.DocumentType) ? dto.DocumentType[0] : ' ';

            var month = dto.ExpenseDate.Month;
            var year = dto.ExpenseDate.Year;
            var overdraftItems = await CalculateOverdraftsAsync(dto.ExpenseDetails, month, year, null);
            var hasOverdraft = overdraftItems.Any();

            var entity = new ExpenseHeader
            {
                ExpenseDate = dto.ExpenseDate,
                MonetaryFundId = dto.MonetaryFundId,
                DocumentType = documentType,
                CommerceName = dto.CommerceName,
                Observations = dto.Observations,
                TotalAmount = totalAmount,
                State = true,
                HasOverdraft = hasOverdraft,
                ExpenseDetails = dto.ExpenseDetails.Select(d => new ExpenseDetail
                {
                    ExpenseTypeId = d.ExpenseTypeId,
                    Amount = d.Amount
                }).ToList()
            };

            await _repository.AddWithBalanceUpdateAsync(entity, totalAmount, _monetaryFundRepository);

            var response = new CreateExpenseResponseDto
            {
                Success = true,
                Message = hasOverdraft 
                    ? "Gasto registrado con observaciones." 
                    : "Gasto registrado correctamente.",
                HasOverdraft = hasOverdraft,
                OverdraftItems = overdraftItems,
                Data = new ExpenseDataDto
                {
                    ExpenseHeaderId = entity.ExpenseHeaderId,
                    Date = entity.ExpenseDate,
                    TotalAmount = totalAmount
                }
            };

            return response;
        }

        private async Task<List<OverdraftItemDto>> CalculateOverdraftsAsync(
            List<CreateExpenseDetailDto> expenseDetails, 
            int month, 
            int year,
            int? expenseHeaderId = null)
        {
            var overdraftItems = new List<OverdraftItemDto>();

            var budgets = await _budgetRepository.GetBudgetsByMonthYearAsync(month, year);

            var executedBefore = await _budgetRepository.GetExecutedAmountsByMonthYearAsync(month, year, expenseHeaderId);

            var allExpenseTypes = await _expenseTypeRepository.GetAllAsync();
            var expenseTypesDict = allExpenseTypes.ToDictionary(et => et.ExpenseTypeId, et => et);

            foreach (var detail in expenseDetails)
            {
                if (!budgets.ContainsKey(detail.ExpenseTypeId))
                {
                    continue;
                }

                var budget = budgets[detail.ExpenseTypeId];
                var executedBeforeAmount = executedBefore.ContainsKey(detail.ExpenseTypeId) 
                    ? executedBefore[detail.ExpenseTypeId] 
                    : 0;
                var executedAfterAmount = executedBeforeAmount + detail.Amount;

                if (executedAfterAmount > budget)
                {
                    var expenseType = expenseTypesDict.ContainsKey(detail.ExpenseTypeId)
                        ? expenseTypesDict[detail.ExpenseTypeId]
                        : null;

                    overdraftItems.Add(new OverdraftItemDto
                    {
                        ExpenseTypeId = detail.ExpenseTypeId,
                        ExpenseTypeName = expenseType?.ExpenseTypeName ?? "Desconocido",
                        Budget = budget,
                        ExecutedBefore = executedBeforeAmount,
                        ExecutedAfter = executedAfterAmount,
                        Excess = executedAfterAmount - budget
                    });
                }
            }

            return overdraftItems;
        }

    }
}
