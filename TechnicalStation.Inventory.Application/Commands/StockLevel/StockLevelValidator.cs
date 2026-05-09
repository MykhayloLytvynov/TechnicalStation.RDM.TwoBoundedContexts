using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.Location;
using TechnicalStation.Inventory.Application.Commands.Part;
using TechnicalStation.Inventory.Application.Commands.SupplyItem;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel
{
	public class StockLevelValidator : IStockLevelValidator
	{
		private CheckIfStockLevelExistsActivity checkIfStockLevelExistsActivity;
		private CheckIfPartExistsActivity checkIfPartExistsActivity;
		private CheckIfSupplyItemExistsActivity checkIfSupplyItemExistsActivity;
		private CheckIfLocationExistsActivity checkIfLocationExistsActivity;
		
		
		public StockLevelValidator(IStockLevelRepository stockLevelRepository , IPartRepository partRepository, ISupplyItemRepository supplyItemRepository, ILocationRepository locationRepository)
		{
			this.checkIfStockLevelExistsActivity = new CheckIfStockLevelExistsActivity(stockLevelRepository);
			this.checkIfPartExistsActivity = new CheckIfPartExistsActivity(partRepository);
			this.checkIfSupplyItemExistsActivity = new CheckIfSupplyItemExistsActivity(supplyItemRepository);
			this.checkIfLocationExistsActivity = new CheckIfLocationExistsActivity(locationRepository);
			
		}
		
		public async Task Validate(Domain.StockLevel.StockLevel stockLevel)
		{
			await this.checkIfPartExistsActivity.Execute(stockLevel.PartId);
			await this.checkIfSupplyItemExistsActivity.Execute(stockLevel.SupplyItemId);
			await this.checkIfLocationExistsActivity.Execute(stockLevel.LocationId);

            if (stockLevel.Id == 0)
            {
                await this.checkIfStockLevelExistsActivity.Execute(stockLevel, true);
            }
		}
	}
}

