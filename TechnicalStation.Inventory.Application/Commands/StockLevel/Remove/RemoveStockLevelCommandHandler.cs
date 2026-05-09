using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.StockLevel.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel.Remove
{
	public class RemoveStockLevelCommandHandler : StockLevelCommandHandlerBase<RemoveStockLevelCommand>
	{
	
		public RemoveStockLevelCommandHandler(IStockLevelRepository repository) : base(repository)
		{
		}
		
		public override async Task Handle(RemoveStockLevelCommand command)
		{
			int stockLevelId = command.StockLevelId;
			
			Domain.StockLevel.StockLevel stockLevelToRemove = await this.checkIfExists.Execute(stockLevelId);
			stockLevelToRemove.DeleteStockLevel();
			
			await repository.DeleteAsync(stockLevelId);
			
			await this.PublishEvents(stockLevelToRemove.Events);
		}
	}
}

