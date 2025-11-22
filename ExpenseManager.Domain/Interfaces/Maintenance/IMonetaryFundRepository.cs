using ExpenseManager.Domain.Entities.Maintenance;

namespace ExpenseManager.Domain.Interfaces.Maintenance
{
    public interface IMonetaryFundRepository
    {
        Task<IEnumerable<MonetaryFund>> GetAllAsync();
        Task<MonetaryFund?> GetByIdAsync(int id);
        Task<MonetaryFund> AddAsync(MonetaryFund entity);
        Task<MonetaryFund> AddWithAutoCodeAsync(MonetaryFund entity);
        Task<MonetaryFund> UpdateAsync(MonetaryFund entity);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsByNameAsync(string name, int excludeId);
        Task<bool> UpdateBalanceAsync(int monetaryFundId, decimal amount, bool isAddition);
        Task<bool> UpdateBalanceWithoutSaveAsync(int monetaryFundId, decimal amount, bool isAddition);
    }
}
