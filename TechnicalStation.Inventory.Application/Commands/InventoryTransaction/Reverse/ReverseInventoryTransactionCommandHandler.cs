using System;
using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Reverse
{
	public class ReverseInventoryTransactionCommandHandler : InventoryTransactionCommandHandlerBase<ReverseInventoryTransactionCommand>
	{
		private IInventoryTransactionValidator inventoryTransactionValidator;
		private IInventoryTransactionRepository inventoryTransactionRepository;
		
		public ReverseInventoryTransactionCommandHandler(IInventoryTransactionRepository inventoryTransactionRepository , IStockLevelRepository stockLevelRepository) : base(inventoryTransactionRepository)
		{
			this.inventoryTransactionRepository = inventoryTransactionRepository;
			this.inventoryTransactionValidator = new InventoryTransactionValidator(inventoryTransactionRepository , stockLevelRepository);
		}
		
		public override async Task Handle(ReverseInventoryTransactionCommand command)
		{
			int inventoryTransactionId = command.InventoryTransactionId;
			
			Domain.InventoryTransaction.InventoryTransaction existingInventoryTransaction = await repository.GetByIdAsync(inventoryTransactionId);
			
			try
			{
				existingInventoryTransaction.ReverseInventoryTransaction(command.ReversingTransactionId, command.Reason, command.ReversedAt, command.ModifyTime, this.inventoryTransactionValidator);
				
				await this.inventoryTransactionRepository.ReverseInventoryTransactionAsync(command.InventoryTransactionId, command.ReversingTransactionId, command.Reason, command.ReversedAt);
				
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

