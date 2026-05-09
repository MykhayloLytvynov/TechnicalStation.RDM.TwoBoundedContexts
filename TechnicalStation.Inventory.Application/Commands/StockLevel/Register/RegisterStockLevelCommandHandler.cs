using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.StockLevel.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel.Register
{
	public class RegisterStockLevelCommandHandler : StockLevelCommandHandlerBase<RegisterStockLevelCommand, RegisterStockLevelCommandResult>
	{
		private IStockLevelValidator stockLevelValidator;
		
		public RegisterStockLevelCommandHandler(IStockLevelRepository stockLevelRepository , IPartRepository partRepository, ISupplyItemRepository supplyItemRepository, ILocationRepository locationRepository) : base(stockLevelRepository)
		{
			this.stockLevelValidator = new StockLevelValidator(stockLevelRepository , partRepository, supplyItemRepository, locationRepository);
		}
		
		public override async Task<RegisterStockLevelCommandResult> Handle(RegisterStockLevelCommand command)
		{
			Domain.StockLevel.StockLevel stockLevel = new Domain.StockLevel.StockLevel(command.PartId,
			command.SupplyItemId,
			command.LocationId,
			command.InitialQuantity,
            0,
			this.stockLevelValidator);
			
			await repository.AddAsync(stockLevel);
			
			stockLevel.CommitCreation(stockLevel.Id);
			
			await this.PublishEvents(stockLevel.Events);
			
			Domain.StockLevel.StockLevel existingStockLevel = await repository.GetByIdAsync(stockLevel.Id, false);
			
			await this.PublishEvents(stockLevel.Events);
			
			return new RegisterStockLevelCommandResult(existingStockLevel.Id,
			existingStockLevel.ModifyTime);
		}
		
	}
}

