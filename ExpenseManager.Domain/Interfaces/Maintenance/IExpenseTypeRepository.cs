using ExpenseManager.Domain.Entities.Maintenance;

namespace ExpenseManager.Domain.Interfaces.Maintenance
{
    public interface IExpenseTypeRepository
    {
        Task<IEnumerable<ExpenseType>> GetAllAsync();
        Task<ExpenseType?> GetByIdAsync(int idExpenseType);
        Task<ExpenseType> AddAsync(ExpenseType entity);
        Task<ExpenseType> AddWithAutoCodeAsync(ExpenseType entity);
        Task<ExpenseType> UpdateAsync(ExpenseType entity);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsByNameAsync(string name, int excludeId);
    }
}
