using ExpenseManager.Domain.Entities.Maintenance;
using ExpenseManager.Domain.Interfaces.Maintenance;
using ExpenseManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManager.Infrastructure.Repository.Maintenance
{
    public class ExpenseTypeRepository : IExpenseTypeRepository
    {
        private readonly ExpenseManagerDbContext _dbContext;

        public ExpenseTypeRepository(ExpenseManagerDbContext context)
        {
            _dbContext = context;
        }

        public async Task<IEnumerable<ExpenseType>> GetAllAsync()
        {
            return await _dbContext.ExpenseTypes.AsNoTracking().ToListAsync();
        }

        public async Task<ExpenseType?> GetByIdAsync(int id)
        {
            return await _dbContext.ExpenseTypes.FindAsync(id);
        }

        public async Task<ExpenseType> AddAsync(ExpenseType entity)
        {
            _dbContext.ExpenseTypes.Add(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<ExpenseType> AddWithAutoCodeAsync(ExpenseType entity)
        {
            var tempCode = $"T{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 1000000000:D9}";
            entity.ExpenseTypeCode = tempCode;
            
            _dbContext.ExpenseTypes.Add(entity);
            await _dbContext.SaveChangesAsync();
            
            entity.ExpenseTypeCode = $"TG-{entity.ExpenseTypeId:D7}";
            
            _dbContext.ExpenseTypes.Update(entity);
            await _dbContext.SaveChangesAsync();
            
            return entity;
        }

        public async Task<ExpenseType> UpdateAsync(ExpenseType entity)
        {
            _dbContext.ExpenseTypes.Update(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var e = await _dbContext.ExpenseTypes.FindAsync(id);
            if (e == null)
                return false;
            e.ExpenseTypeState = false; 
            e.ExpenseTypeDateCreated = DateTime.Now;
            _dbContext.ExpenseTypes.Update(e);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByNameAsync(string name, int excludeId)
        {
            return await _dbContext.ExpenseTypes
                .AnyAsync(e => e.ExpenseTypeName == name && e.ExpenseTypeId != excludeId);
        }

    }
}
