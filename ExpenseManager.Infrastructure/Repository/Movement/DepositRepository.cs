using ExpenseManager.Domain.Entities.Movement;
using ExpenseManager.Domain.Interfaces.Movement;
using ExpenseManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManager.Infrastructure.Repository.Movement
{
    public class DepositRepository : IDepositRepository
    {
        private readonly ExpenseManagerDbContext _dbContext;

        public DepositRepository(ExpenseManagerDbContext context)
        {
            _dbContext = context;
        }

        public async Task<IEnumerable<Deposit>> GetAllAsync()
        {
            return await _dbContext.Deposits
                .Include(d => d.MonetaryFund)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Deposit?> GetByIdAsync(int id)
        {
            return await _dbContext.Deposits
                .Include(d => d.MonetaryFund)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.DepositId == id);
        }

        public async Task<Deposit> AddAsync(Deposit entity)
        {
            _dbContext.Deposits.Add(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<Deposit> AddWithTransactionAsync(Deposit entity, Func<Task> additionalOperation)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                _dbContext.Deposits.Add(entity);
                await _dbContext.SaveChangesAsync();

                await additionalOperation();

                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return entity;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
