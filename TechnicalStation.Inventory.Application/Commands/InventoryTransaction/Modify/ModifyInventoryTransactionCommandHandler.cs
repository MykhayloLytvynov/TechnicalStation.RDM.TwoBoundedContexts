using System;
using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Modify
{
	public class ModifyInventoryTransactionCommandHandler : InventoryTransactionCommandHandlerBase<ModifyInventoryTransactionCommand>
	{
		private IInventoryTransactionValidator inventoryTransactionValidator;
		private IInventoryTransactionRepository inventoryTransactionRepository;
		
		public ModifyInventoryTransactionCommandHandler(IInventoryTransactionRepository inventoryTransactionRepository , IStockLevelRepository stockLevelRepository) : base(inventoryTransactionRepository)
		{
			this.inventoryTransactionRepository = inventoryTransactionRepository;
			this.inventoryTransactionValidator = new InventoryTransactionValidator(inventoryTransactionRepository , stockLevelRepository);
		}
		
		public override async Task Handle(ModifyInventoryTransactionCommand command)
		{
			int inventoryTransactionId = command.InventoryTransactionId;
			
			Domain.InventoryTransaction.InventoryTransaction existingInventoryTransaction = await repository.GetByIdAsync(inventoryTransactionId);
			
			try
			{
				existingInventoryTransaction.UpdateInventoryTransaction(command.Notes, command.ModifyTime, this.inventoryTransactionValidator);
				
				await this.inventoryTransactionRepository.UpdateAsync(existingInventoryTransaction);
				
				await this.PublishEvents(existingInventoryTransaction.Events);
			}
			catch(Exception ex)
			{
				throw ex;
			}
			finally
			{
				repository.Free(inventoryTransactionId);
			}
		}
	}
}

