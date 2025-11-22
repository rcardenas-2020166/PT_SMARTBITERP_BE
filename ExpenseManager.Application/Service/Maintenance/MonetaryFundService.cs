using ExpenseManager.Application.DTO.Maintenance;
using ExpenseManager.Domain.Entities.Maintenance;
using ExpenseManager.Domain.Interfaces.Maintenance;

namespace ExpenseManager.Application.Service.Maintenance
{
    public class MonetaryFundService
    {
        private readonly IMonetaryFundRepository _repository;

        public MonetaryFundService(IMonetaryFundRepository repo)
        {
            _repository = repo;
        }

        public async Task<IEnumerable<MonetaryFundDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();

            return entities.Select(e => new MonetaryFundDto
            {
                MonetaryFundId = e.MonetaryFundId,
                MonetaryFundCode = e.MonetaryFundCode,
                MonetaryFundName = e.MonetaryFundName,
                MonetaryFundType = e.MonetaryFundType,
                BankName = e.BankName,
                AccountNumber = e.AccountNumber,
                InitialBalance = e.InitialBalance,
                CurrentBalance = e.CurrentBalance,
                MonetaryFundDescription = e.MonetaryFundDescription,
                MonetaryFundState = e.MonetaryFundState,
                MonetaryFundDateCreated = e.MonetaryFundDateCreated,
                MonetaryFundDateModified = e.MonetaryFundDateModified
            });
        }

        public async Task<MonetaryFundDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);

            if (entity == null)
                return null;

            return new MonetaryFundDto
            {
                MonetaryFundId = entity.MonetaryFundId,
                MonetaryFundCode = entity.MonetaryFundCode,
                MonetaryFundName = entity.MonetaryFundName,
                MonetaryFundType = entity.MonetaryFundType,
                BankName = entity.BankName,
                AccountNumber = entity.AccountNumber,
                InitialBalance = entity.InitialBalance,
                CurrentBalance = entity.CurrentBalance,
                MonetaryFundDescription = entity.MonetaryFundDescription,
                MonetaryFundState = entity.MonetaryFundState,
                MonetaryFundDateCreated = entity.MonetaryFundDateCreated,
                MonetaryFundDateModified = entity.MonetaryFundDateModified
            };
        }

        public async Task<UpdateCreateMonetaryFundDto> CreateAsync(UpdateCreateMonetaryFundDto dto)
        {
            var entity = new MonetaryFund
            {
                MonetaryFundCode = string.Empty,
                MonetaryFundName = dto.MonetaryFundName,
                MonetaryFundType = dto.MonetaryFundType,
                BankName = dto.BankName,
                AccountNumber = dto.AccountNumber,
                InitialBalance = dto.InitialBalance,
                CurrentBalance = dto.CurrentBalance == 0 ? dto.InitialBalance : dto.CurrentBalance,
                MonetaryFundDescription = dto.MonetaryFundDescription,
                MonetaryFundState = dto.MonetaryFundState
            };

            var saved = await _repository.AddWithAutoCodeAsync(entity);

            dto.MonetaryFundId = saved.MonetaryFundId;
            dto.CurrentBalance = saved.CurrentBalance;
            return dto;
        }

        public async Task<UpdateCreateMonetaryFundDto?> UpdateAsync(UpdateCreateMonetaryFundDto dto)
        {
            var entity = await _repository.GetByIdAsync(dto.MonetaryFundId);
            
            if (entity == null)
                return null;

            var nameExists = await _repository.ExistsByNameAsync(dto.MonetaryFundName, dto.MonetaryFundId);
            if (nameExists)
            {
                throw new InvalidOperationException($"Ya existe un fondo monetario con el nombre '{dto.MonetaryFundName}'.");
            }

            entity.MonetaryFundName = dto.MonetaryFundName;
            entity.MonetaryFundType = dto.MonetaryFundType;
            entity.BankName = dto.BankName;
            entity.AccountNumber = dto.AccountNumber;
            entity.InitialBalance = dto.InitialBalance;
            entity.CurrentBalance = dto.CurrentBalance;
            entity.MonetaryFundDescription = dto.MonetaryFundDescription;
            entity.MonetaryFundDateModified = DateTime.Now;

            await _repository.UpdateAsync(entity);

            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
