using System;
using System.Threading.Tasks;
using TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Base;
using TechnicalStation.Inventory.Application.Contract.Dal;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Remove
{
	public class RemoveInventoryTransactionCommandHandler : InventoryTransactionCommandHandlerBase<RemoveInventoryTransactionCommand>
	{
	
		public RemoveInventoryTransactionCommandHandler(IInventoryTransactionRepository repository) : base(repository)
		{
		}
		
		public override async Task Handle(RemoveInventoryTransactionCommand command)
		{
			int inventoryTransactionId = command.InventoryTransactionId;
			
			Domain.InventoryTransaction.InventoryTransaction inventoryTransactionToRemove = await this.checkIfExists.Execute(inventoryTransactionId);
			try
			{
				inventoryTransactionToRemove.DeleteInventoryTransaction();
				
				await repository.DeleteAsync(inventoryTransactionId);
				
				await this.PublishEvents(inventoryTransactionToRemove.Events);
			}
			catch(Exception ex)
			{
				this.repository.Free(inventoryTransactionId);
				throw ex;
			}
		}
	}
}

