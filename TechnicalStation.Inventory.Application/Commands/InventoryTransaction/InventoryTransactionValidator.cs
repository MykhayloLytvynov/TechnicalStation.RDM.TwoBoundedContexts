using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.StockLevel;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction
{
	public class InventoryTransactionValidator : IInventoryTransactionValidator
	{
		private CheckIfInventoryTransactionExistsActivity checkIfInventoryTransactionExistsActivity;
		private CheckIfStockLevelExistsActivity checkIfStockLevelExistsActivity;
		
		
		public InventoryTransactionValidator(IInventoryTransactionRepository inventoryTransactionRepository , IStockLevelRepository stockLevelRepository)
		{
			this.checkIfInventoryTransactionExistsActivity = new CheckIfInventoryTransactionExistsActivity(inventoryTransactionRepository);
			this.checkIfStockLevelExistsActivity = new CheckIfStockLevelExistsActivity(stockLevelRepository);
			
		}
		
		public async Task Validate(Domain.InventoryTransaction.InventoryTransaction inventoryTransaction)
		{
			await this.checkIfStockLevelExistsActivity.Execute(inventoryTransaction.StockLevelId);
			
			if(inventoryTransaction.Id == 0)
			{
				await this.checkIfInventoryTransactionExistsActivity.Execute(inventoryTransaction, true);
			}
		}
	}
}

