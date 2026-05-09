using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.StockLevel;
using TechnicalStation.Inventory.Application.Commands.StockLevel.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel.TransferStock
{
	public class TransferStockCommandHandler : StockLevelCommandHandlerBase<TransferStockCommand>
	{
		private IStockLevelValidator stockLevelValidator;
		private IStockLevelRepository stockLevelRepository;
		
		public TransferStockCommandHandler(IStockLevelRepository stockLevelRepository , IPartRepository partRepository, ISupplyItemRepository supplyItemRepository, ILocationRepository locationRepository) : base(stockLevelRepository)
		{
			this.stockLevelRepository = stockLevelRepository;
			this.stockLevelValidator = new StockLevelValidator(stockLevelRepository , partRepository, supplyItemRepository, locationRepository);
		}
		
		public override async Task Handle(TransferStockCommand command)
		{
			int stockLevelId = command.StockLevelId;
			
			Domain.StockLevel.StockLevel existedStockLevel = await repository.GetByIdAsync(stockLevelId);
			
			existedStockLevel.TransferStock(command.Quantity, command.TargetLocationId, command.ModifyTime, this.stockLevelValidator);
			
			await this.stockLevelRepository.TransferStockAsync(command.StockLevelId, command.Quantity, command.TargetLocationId);
			
			await this.PublishEvents(existedStockLevel.Events);
			
			repository.Free(stockLevelId);
		}
		
	}
}

