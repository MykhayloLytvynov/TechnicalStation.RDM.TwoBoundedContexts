using System.Data;
using System.Threading.Tasks;
using Common.Application.Contract.Service;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction
{
	public class CheckIfInventoryTransactionExistsActivity : ICheckIfExistsActivity<Domain.InventoryTransaction.InventoryTransaction>
	{
		private IInventoryTransactionRepository inventoryTransactionRepository;
		
		public CheckIfInventoryTransactionExistsActivity(IInventoryTransactionRepository inventoryTransactionRepository)
		{
			this.inventoryTransactionRepository = inventoryTransactionRepository;
		}
		
		public async Task<Domain.InventoryTransaction.InventoryTransaction> Execute(int id, bool throwIfDoesNotExist = true)
		{
			Domain.InventoryTransaction.InventoryTransaction existedEntity = await this.inventoryTransactionRepository.GetByIdAsync(id, false);
			
			if (existedEntity == null && throwIfDoesNotExist)
			{
				string message = $"InventoryTransaction with Id: {id} does not exist.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
		public async Task<Domain.InventoryTransaction.InventoryTransaction> Execute(Domain.InventoryTransaction.InventoryTransaction entity, bool throwIfExists = true)
		{
			Domain.InventoryTransaction.InventoryTransaction existedEntity = await this.inventoryTransactionRepository.GetByStockLevelIdAndTypeAndWorkIdAndDateAsync(entity.StockLevelId, entity.TransactionType, entity.WorkId, entity.TransactionDate);
			
			if (existedEntity != null && throwIfExists)
			{
				string message = $"InventoryTransaction for StockLevelId: {existedEntity.StockLevelId}, Type: {existedEntity.TransactionType}, WorkId: {existedEntity.WorkId}, Date: {existedEntity.TransactionDate} already exists.";
				
				throw new DataException(message);
			}
			
			return existedEntity;
		}
		
	}
}

