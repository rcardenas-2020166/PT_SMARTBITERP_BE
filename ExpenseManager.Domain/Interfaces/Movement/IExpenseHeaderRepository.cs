using ExpenseManager.Domain.Entities.Movement;
using ExpenseManager.Domain.Interfaces.Maintenance;

namespace ExpenseManager.Domain.Interfaces.Movement
{
    public interface IExpenseHeaderRepository
    {
        Task<IEnumerable<ExpenseHeader>> GetAllAsync();
        Task<ExpenseHeader?> GetByIdAsync(int id);
        Task<ExpenseHeader?> GetByIdWithTrackingAsync(int id);
        Task<ExpenseHeader> AddAsync(ExpenseHeader entity);
        Task<ExpenseHeader> AddWithBalanceUpdateAsync(ExpenseHeader entity, decimal totalAmount, IMonetaryFundRepository monetaryFundRepository);
        Task<ExpenseHeader> UpdateAsync(ExpenseHeader entity);
        Task<bool> UpdateHasOverdraftAsync(int expenseHeaderId, bool hasOverdraft);
        Task<bool> DeleteAsync(int id);
    }
}
