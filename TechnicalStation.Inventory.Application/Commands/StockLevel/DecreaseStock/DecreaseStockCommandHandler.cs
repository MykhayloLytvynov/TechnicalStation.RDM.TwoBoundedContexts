using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.StockLevel;
using TechnicalStation.Inventory.Application.Commands.StockLevel.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel.DecreaseStock
{
	public class DecreaseStockCommandHandler : StockLevelCommandHandlerBase<DecreaseStockCommand>
	{
		private IStockLevelValidator stockLevelValidator;
		private IStockLevelRepository stockLevelRepository;
		
		public DecreaseStockCommandHandler(IStockLevelRepository stockLevelRepository , IPartRepository partRepository, ISupplyItemRepository supplyItemRepository, ILocationRepository locationRepository) : base(stockLevelRepository)
		{
			this.stockLevelRepository = stockLevelRepository;
			this.stockLevelValidator = new StockLevelValidator(stockLevelRepository , partRepository, supplyItemRepository, locationRepository);
		}
		
		public override async Task Handle(DecreaseStockCommand command)
		{
			int stockLevelId = command.StockLevelId;
			
			Domain.StockLevel.StockLevel existedStockLevel = await repository.GetByIdAsync(stockLevelId);
			
			existedStockLevel.DecreaseStock(command.Quantity, command.ModifyTime, this.stockLevelValidator);
			
			await this.stockLevelRepository.DecreaseStockAsync(command.StockLevelId, command.Quantity);
			
			await this.PublishEvents(existedStockLevel.Events);
			
			repository.Free(stockLevelId);
		}
		
	}
}

