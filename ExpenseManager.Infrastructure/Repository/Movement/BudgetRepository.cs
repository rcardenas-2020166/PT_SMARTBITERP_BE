using ExpenseManager.Domain.Entities.Movement;
using ExpenseManager.Domain.Entities.Maintenance;
using ExpenseManager.Domain.Interfaces.Movement;
using ExpenseManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManager.Infrastructure.Repository.Movement
{
    public class BudgetRepository : IBudgetRepository
    {
        private readonly ExpenseManagerDbContext _dbContext;

        public BudgetRepository(ExpenseManagerDbContext context)
        {
            _dbContext = context;
        }

        public async Task<IEnumerable<Budget>> GetAllAsync()
        {
            return await _dbContext.Budgets
                .Include(b => b.ExpenseType)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Budget?> GetByIdAsync(int id)
        {
            return await _dbContext.Budgets
                .Include(b => b.ExpenseType)
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.BudgetId == id);
        }

        public async Task<Budget> AddAsync(Budget entity)
        {
            _dbContext.Budgets.Add(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<Budget>> AddRangeAsync(IEnumerable<Budget> entities)
        {
            _dbContext.Budgets.AddRange(entities);
            await _dbContext.SaveChangesAsync();
            return entities;
        }

        public async Task<BudgetReportData> GetBudgetReportDataAsync(int month, int year)
        {
            var budgets = await _dbContext.Budgets
                .Where(b => b.Month == month && b.Year == year)
                .Select(b => new BudgetInfo
                {
                    ExpenseTypeId = b.ExpenseTypeId,
                    BudgetAmount = b.BudgetAmount
                })
                .AsNoTracking()
                .ToListAsync();

            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var executedAmounts = await _dbContext.ExpenseHeaders
                .Where(eh => eh.ExpenseDate >= startDate && 
                            eh.ExpenseDate <= endDate && 
                            eh.State == true)
                .SelectMany(eh => eh.ExpenseDetails)
                .GroupBy(ed => ed.ExpenseTypeId)
                .Select(g => new ExecutedAmountInfo
                {
                    ExpenseTypeId = g.Key,
                    ExecutedAmount = g.Sum(ed => ed.Amount)
                })
                .AsNoTracking()
                .ToListAsync();

            var expenseTypeIds = budgets.Select(b => b.ExpenseTypeId)
                .Union(executedAmounts.Select(e => e.ExpenseTypeId))
                .Distinct()
                .ToList();

            var expenseTypes = await _dbContext.ExpenseTypes
                .Where(et => expenseTypeIds.Contains(et.ExpenseTypeId))
                .Select(et => new ExpenseTypeInfo
                {
                    ExpenseTypeId = et.ExpenseTypeId,
                    ExpenseTypeCode = et.ExpenseTypeCode,
                    ExpenseTypeName = et.ExpenseTypeName
                })
                .AsNoTracking()
                .ToListAsync();

            return new BudgetReportData
            {
                ExpenseTypes = expenseTypes,
                Budgets = budgets,
                ExecutedAmounts = executedAmounts
            };
        }

        public async Task<Dictionary<int, decimal>> GetBudgetsByMonthYearAsync(int month, int year)
        {
            var budgets = await _dbContext.Budgets
                .Where(b => b.Month == month && b.Year == year)
                .Select(b => new { b.ExpenseTypeId, b.BudgetAmount })
                .AsNoTracking()
                .ToListAsync();

            return budgets.ToDictionary(b => b.ExpenseTypeId, b => b.BudgetAmount);
        }

        public async Task<Dictionary<int, decimal>> GetExecutedAmountsByMonthYearAsync(int month, int year, int? excludeExpenseHeaderId = null)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var query = _dbContext.ExpenseHeaders
                .Where(eh => eh.ExpenseDate >= startDate && 
                            eh.ExpenseDate <= endDate && 
                            eh.State == true);

            if (excludeExpenseHeaderId.HasValue)
            {
                query = query.Where(eh => eh.ExpenseHeaderId != excludeExpenseHeaderId.Value);
            }

            var executedAmounts = await query
                .SelectMany(eh => eh.ExpenseDetails)
                .GroupBy(ed => ed.ExpenseTypeId)
                .Select(g => new { ExpenseTypeId = g.Key, ExecutedAmount = g.Sum(ed => ed.Amount) })
                .AsNoTracking()
                .ToListAsync();

            return executedAmounts.ToDictionary(e => e.ExpenseTypeId, e => e.ExecutedAmount);
        }
    }
}
