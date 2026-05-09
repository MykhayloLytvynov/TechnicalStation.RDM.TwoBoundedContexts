using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.StockLevel;
using TechnicalStation.Inventory.Application.Commands.StockLevel.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel.IncreaseStock
{
	public class IncreaseStockCommandHandler : StockLevelCommandHandlerBase<IncreaseStockCommand>
	{
		private IStockLevelValidator stockLevelValidator;
		private IStockLevelRepository stockLevelRepository;
		
		public IncreaseStockCommandHandler(IStockLevelRepository stockLevelRepository , IPartRepository partRepository, ISupplyItemRepository supplyItemRepository, ILocationRepository locationRepository) : base(stockLevelRepository)
		{
			this.stockLevelRepository = stockLevelRepository;
			this.stockLevelValidator = new StockLevelValidator(stockLevelRepository , partRepository, supplyItemRepository, locationRepository);
		}
		
		public override async Task Handle(IncreaseStockCommand command)
		{
			int stockLevelId = command.StockLevelId;
			
			Domain.StockLevel.StockLevel existedStockLevel = await repository.GetByIdAsync(stockLevelId);
			
			existedStockLevel.IncreaseStock(command.Quantity, command.ModifyTime, this.stockLevelValidator);
			
			await this.stockLevelRepository.IncreaseStockAsync(command.StockLevelId, command.Quantity);
			
			await this.PublishEvents(existedStockLevel.Events);
			
			repository.Free(stockLevelId);
		}
		
	}
}

