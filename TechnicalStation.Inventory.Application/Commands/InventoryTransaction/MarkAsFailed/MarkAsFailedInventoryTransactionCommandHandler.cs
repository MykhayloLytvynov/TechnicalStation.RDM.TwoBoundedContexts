using System;
using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.MarkAsFailed
{
	public class MarkAsFailedInventoryTransactionCommandHandler : InventoryTransactionCommandHandlerBase<MarkAsFailedInventoryTransactionCommand>
	{
		private IInventoryTransactionValidator inventoryTransactionValidator;
		private IInventoryTransactionRepository inventoryTransactionRepository;
		
		public MarkAsFailedInventoryTransactionCommandHandler(IInventoryTransactionRepository inventoryTransactionRepository , IStockLevelRepository stockLevelRepository) : base(inventoryTransactionRepository)
		{
			this.inventoryTransactionRepository = inventoryTransactionRepository;
			this.inventoryTransactionValidator = new InventoryTransactionValidator(inventoryTransactionRepository , stockLevelRepository);
		}
		
		public override async Task Handle(MarkAsFailedInventoryTransactionCommand command)
		{
			int inventoryTransactionId = command.InventoryTransactionId;
			
			Domain.InventoryTransaction.InventoryTransaction existingInventoryTransaction = await repository.GetByIdAsync(inventoryTransactionId);
			
			try
			{
				existingInventoryTransaction.MarkAsFailedInventoryTransaction(command.FailureReason, command.ModifyTime, this.inventoryTransactionValidator);
				
				await this.inventoryTransactionRepository.MarkAsFailedInventoryTransactionAsync(command.InventoryTransactionId, command.FailureReason);
				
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

