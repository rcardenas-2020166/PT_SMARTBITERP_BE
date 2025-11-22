using ExpenseManager.Domain.Entities.Maintenance;
using ExpenseManager.Domain.Interfaces.Maintenance;
using ExpenseManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManager.Infrastructure.Repository.Maintenance
{
    public class MonetaryFundRepository : IMonetaryFundRepository
    {
        private readonly ExpenseManagerDbContext _dbContext;

        public MonetaryFundRepository(ExpenseManagerDbContext context)
        {
            _dbContext = context;
        }

        public async Task<IEnumerable<MonetaryFund>> GetAllAsync()
        {
            return await _dbContext.MonetaryFunds.AsNoTracking().ToListAsync();
        }

        public async Task<MonetaryFund?> GetByIdAsync(int id)
        {
            return await _dbContext.MonetaryFunds.FindAsync(id);
        }

        public async Task<MonetaryFund> AddAsync(MonetaryFund entity)
        {
            _dbContext.MonetaryFunds.Add(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<MonetaryFund> AddWithAutoCodeAsync(MonetaryFund entity)
        {
            var tempCode = $"M{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 1000000000:D9}";
            entity.MonetaryFundCode = tempCode;
            
            _dbContext.MonetaryFunds.Add(entity);
            await _dbContext.SaveChangesAsync();
            
            entity.MonetaryFundCode = $"FM-{entity.MonetaryFundId:D7}";
            
            _dbContext.MonetaryFunds.Update(entity);
            await _dbContext.SaveChangesAsync();
            
            return entity;
        }

        public async Task<MonetaryFund> UpdateAsync(MonetaryFund entity)
        {
            _dbContext.MonetaryFunds.Update(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _dbContext.MonetaryFunds.FindAsync(id);
            if (entity == null)
                return false;
            entity.MonetaryFundState = false;
            entity.MonetaryFundDateModified = DateTime.Now;
            _dbContext.MonetaryFunds.Update(entity);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByNameAsync(string name, int excludeId)
        {
            return await _dbContext.MonetaryFunds
                .AnyAsync(m => m.MonetaryFundName == name && m.MonetaryFundId != excludeId);
        }

        public async Task<bool> UpdateBalanceAsync(int monetaryFundId, decimal amount, bool isAddition)
        {
            var monetaryFund = await _dbContext.MonetaryFunds.FindAsync(monetaryFundId);
            if (monetaryFund == null)
                return false;

            if (isAddition)
            {
                monetaryFund.CurrentBalance += amount;
            }
            else
            {
                monetaryFund.CurrentBalance -= amount;
            }

            _dbContext.MonetaryFunds.Update(monetaryFund);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateBalanceWithoutSaveAsync(int monetaryFundId, decimal amount, bool isAddition)
        {
            var monetaryFund = await _dbContext.MonetaryFunds.FindAsync(monetaryFundId);
            if (monetaryFund == null)
                return false;

            if (isAddition)
            {
                monetaryFund.CurrentBalance += amount;
            }
            else
            {
                monetaryFund.CurrentBalance -= amount;
            }

            _dbContext.MonetaryFunds.Update(monetaryFund);
            return true;
        }
    }
}
