using System;
using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.StockLevel.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel.ConsumeReserved
{
	public class ConsumeReservedCommandHandler : StockLevelCommandHandlerBase<ConsumeReservedCommand>
	{
		private IStockLevelValidator stockLevelValidator;
		private IStockLevelRepository stockLevelRepository;
		
		public ConsumeReservedCommandHandler(IStockLevelRepository stockLevelRepository , IPartRepository partRepository, ISupplyItemRepository supplyItemRepository, ILocationRepository locationRepository) : base(stockLevelRepository)
		{
			this.stockLevelRepository = stockLevelRepository;
			this.stockLevelValidator = new StockLevelValidator(stockLevelRepository , partRepository, supplyItemRepository, locationRepository);
		}
		
		public override async Task Handle(ConsumeReservedCommand command)
		{
			
			int stockLevelId = command.StockLevelId;
			
			Domain.StockLevel.StockLevel existedStockLevel = await repository.GetByIdAsync(stockLevelId);

            try
            {
                existedStockLevel.ConsumeReserved(command.Quantity, command.ModifyTime, this.stockLevelValidator);

                await this.stockLevelRepository.ConsumeReservedAsync(command.StockLevelId, command.Quantity);

                await this.PublishEvents(existedStockLevel.Events);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                repository.Free(stockLevelId);
            }
		}
		
	}
}

