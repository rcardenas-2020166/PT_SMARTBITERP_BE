using ExpenseManager.Application.DTO.Movement;
using ExpenseManager.Domain.Entities.Movement;
using ExpenseManager.Domain.Interfaces.Movement;
using ExpenseManager.Domain.Interfaces.Maintenance;

namespace ExpenseManager.Application.Service.Movement
{
    public class DepositService
    {
        private readonly IDepositRepository _repository;
        private readonly IMonetaryFundRepository _monetaryFundRepository;

        public DepositService(IDepositRepository repo, IMonetaryFundRepository monetaryFundRepository)
        {
            _repository = repo;
            _monetaryFundRepository = monetaryFundRepository;
        }

        public async Task<IEnumerable<DepositDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();

            return entities.Select(e => new DepositDto
            {
                DepositId = e.DepositId,
                MonetaryFundId = e.MonetaryFundId,
                MonetaryFundName = e.MonetaryFund?.MonetaryFundName ?? string.Empty,
                MonetaryFundCode = e.MonetaryFund?.MonetaryFundCode ?? string.Empty,
                DepositDate = e.DepositDate,
                Amount = e.Amount,
                Observations = e.Observations
            });
        }

        public async Task<CreateDepositDto> CreateAsync(CreateDepositDto dto)
        {
            var monetaryFund = await _monetaryFundRepository.GetByIdAsync(dto.MonetaryFundId);

            if (monetaryFund == null)
            {
                throw new InvalidOperationException($"El fondo monetario con ID {dto.MonetaryFundId} no existe.");
            }

            if (!monetaryFund.MonetaryFundState)
            {
                throw new InvalidOperationException($"El fondo monetario '{monetaryFund.MonetaryFundName}' no está activo.");
            }

            var entity = new Deposit
            {
                MonetaryFundId = dto.MonetaryFundId,
                Amount = dto.Amount,
                Observations = dto.Observations
            };

            await _repository.AddWithTransactionAsync(entity, async () =>
            {
                var balanceUpdated = await _monetaryFundRepository.UpdateBalanceWithoutSaveAsync(dto.MonetaryFundId, dto.Amount, isAddition: true);
                if (!balanceUpdated)
                {
                    throw new InvalidOperationException("Error al actualizar el balance del fondo monetario.");
                }
            });

            return dto;
        }
    }
}
