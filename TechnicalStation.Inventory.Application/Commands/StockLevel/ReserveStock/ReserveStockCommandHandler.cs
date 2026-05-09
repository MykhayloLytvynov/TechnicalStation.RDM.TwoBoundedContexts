using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.StockLevel.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel.ReserveStock
{
	public class ReserveStockCommandHandler : StockLevelCommandHandlerBase<ReserveStockCommand>
	{
		private IStockLevelValidator stockLevelValidator;
		private IStockLevelRepository stockLevelRepository;
		
		public ReserveStockCommandHandler(IStockLevelRepository stockLevelRepository , IPartRepository partRepository, ISupplyItemRepository supplyItemRepository, ILocationRepository locationRepository) : base(stockLevelRepository)
		{
			this.stockLevelRepository = stockLevelRepository;
			this.stockLevelValidator = new StockLevelValidator(stockLevelRepository , partRepository, supplyItemRepository, locationRepository);
		}
		
		public override async Task Handle(ReserveStockCommand command)
		{
			int stockLevelId = command.StockLevelId;
			
			Domain.StockLevel.StockLevel existedStockLevel = await repository.GetByIdAsync(stockLevelId);
			
			existedStockLevel.ReserveStock(command.Quantity, command.ModifyTime, this.stockLevelValidator);
			
			await this.stockLevelRepository.ReserveStockAsync(command.StockLevelId, command.Quantity);
			
			await this.PublishEvents(existedStockLevel.Events);
			
			repository.Free(stockLevelId);
		}
		
	}
}

