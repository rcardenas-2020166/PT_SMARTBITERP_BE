using ExpenseManager.Application.DTO.Maintenance;
using ExpenseManager.Domain.Entities.Maintenance;
using ExpenseManager.Domain.Interfaces.Maintenance;

namespace ExpenseManager.Application.Service.Maintenance
{
    public class ExpenseTypeService
    {
        private readonly IExpenseTypeRepository _repository;

        public ExpenseTypeService(IExpenseTypeRepository repo)
        {
            _repository = repo;
        }

        public async Task<IEnumerable<ExpenseTypeDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();

            return entities.Select(e => new ExpenseTypeDto
            {
                ExpenseTypeId = e.ExpenseTypeId,
                ExpenseTypeCode = e.ExpenseTypeCode,
                ExpenseTypeName = e.ExpenseTypeName,
                ExpenseTypeState = e.ExpenseTypeState,
                ExpenseTypeDateCreated = e.ExpenseTypeDateCreated,
                ExpenseTypeDateModified = e.ExpenseTypeDateModified
            });
        }

        public async Task<ExpenseTypeDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);

            if (entity == null)
                return null;

            return new ExpenseTypeDto
            {
                ExpenseTypeId = entity.ExpenseTypeId,
                ExpenseTypeCode = entity.ExpenseTypeCode,
                ExpenseTypeName = entity.ExpenseTypeName,
                ExpenseTypeState = entity.ExpenseTypeState,
                ExpenseTypeDateCreated = entity.ExpenseTypeDateCreated,
                ExpenseTypeDateModified = entity.ExpenseTypeDateModified
            };
        }

        public async Task<UpdateCreateExpenseTypeDto> CreateAsync(UpdateCreateExpenseTypeDto dto)
        {
            var entity = new ExpenseType
            {
                ExpenseTypeCode = string.Empty,
                ExpenseTypeName = dto.ExpenseTypeName,
                ExpenseTypeState = dto.ExpenseTypeState,
                ExpenseTypeDateCreated = DateTime.Now
            };

            var saved = await _repository.AddWithAutoCodeAsync(entity);

            dto.ExpenseTypeId = saved.ExpenseTypeId;
            dto.ExpenseTypeCode = saved.ExpenseTypeCode;
            return dto;
        }

        public async Task<UpdateCreateExpenseTypeDto?> UpdateAsync(UpdateCreateExpenseTypeDto dto)
        {
            var entity = await _repository.GetByIdAsync(dto.ExpenseTypeId);
            
            if (entity == null)
                return null;

            var nameExists = await _repository.ExistsByNameAsync(dto.ExpenseTypeName, dto.ExpenseTypeId);
            if (nameExists)
            {
                throw new InvalidOperationException($"Ya existe un tipo de gasto con el nombre '{dto.ExpenseTypeName}'.");
            }

            entity.ExpenseTypeCode = dto.ExpenseTypeCode;
            entity.ExpenseTypeName = dto.ExpenseTypeName;
            entity.ExpenseTypeState = dto.ExpenseTypeState;
            entity.ExpenseTypeDateModified = DateTime.Now;

            await _repository.UpdateAsync(entity);

            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
