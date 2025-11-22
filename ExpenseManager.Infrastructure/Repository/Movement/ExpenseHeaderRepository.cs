using ExpenseManager.Domain.Entities.Movement;
using ExpenseManager.Domain.Interfaces.Movement;
using ExpenseManager.Domain.Interfaces.Maintenance;
using ExpenseManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManager.Infrastructure.Repository.Movement
{
    public class ExpenseHeaderRepository : IExpenseHeaderRepository
    {
        private readonly ExpenseManagerDbContext _dbContext;

        public ExpenseHeaderRepository(ExpenseManagerDbContext context)
        {
            _dbContext = context;
        }

        public async Task<IEnumerable<ExpenseHeader>> GetAllAsync()
        {
            return await _dbContext.ExpenseHeaders
                .Include(e => e.MonetaryFund)
                .Include(e => e.ExpenseDetails)
                    .ThenInclude(d => d.ExpenseType)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ExpenseHeader?> GetByIdAsync(int id)
        {
            return await _dbContext.ExpenseHeaders
                .Include(e => e.MonetaryFund)
                .Include(e => e.ExpenseDetails)
                    .ThenInclude(d => d.ExpenseType)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.ExpenseHeaderId == id);
        }

        public async Task<ExpenseHeader?> GetByIdWithTrackingAsync(int id)
        {
            return await _dbContext.ExpenseHeaders
                .Include(e => e.ExpenseDetails)
                .FirstOrDefaultAsync(e => e.ExpenseHeaderId == id);
        }

        public async Task<ExpenseHeader> AddAsync(ExpenseHeader entity)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                _dbContext.ExpenseHeaders.Add(entity);
                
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

        public async Task<ExpenseHeader> AddWithBalanceUpdateAsync(ExpenseHeader entity, decimal totalAmount, IMonetaryFundRepository monetaryFundRepository)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                _dbContext.ExpenseHeaders.Add(entity);
                await _dbContext.SaveChangesAsync();

                // Actualizar el balance del fondo monetario (restar el monto)
                var balanceUpdated = await monetaryFundRepository.UpdateBalanceWithoutSaveAsync(entity.MonetaryFundId, totalAmount, isAddition: false);
                if (!balanceUpdated)
                {
                    throw new InvalidOperationException("Error al actualizar el balance del fondo monetario.");
                }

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

        public async Task<ExpenseHeader> UpdateAsync(ExpenseHeader entity)
        {
            _dbContext.ExpenseHeaders.Update(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> UpdateHasOverdraftAsync(int expenseHeaderId, bool hasOverdraft)
        {
            var entity = await _dbContext.ExpenseHeaders.FindAsync(expenseHeaderId);
            if (entity == null)
                return false;
            
            entity.HasOverdraft = hasOverdraft;
            _dbContext.ExpenseHeaders.Update(entity);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _dbContext.ExpenseHeaders.FindAsync(id);
            if (entity == null)
                return false;
            entity.State = false;
            _dbContext.ExpenseHeaders.Update(entity);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
