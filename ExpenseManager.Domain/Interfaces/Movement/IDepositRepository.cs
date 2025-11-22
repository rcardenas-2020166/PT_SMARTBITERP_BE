using ExpenseManager.Domain.Entities.Movement;

namespace ExpenseManager.Domain.Interfaces.Movement
{
    public interface IDepositRepository
    {
        Task<IEnumerable<Deposit>> GetAllAsync();
        Task<Deposit?> GetByIdAsync(int id);
        Task<Deposit> AddAsync(Deposit entity);
        Task<Deposit> AddWithTransactionAsync(Deposit entity, Func<Task> additionalOperation);
    }
}
