using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Remove
{
	public class RemoveInventoryTransactionCommand : CommandBase
	{
		public int InventoryTransactionId { get; }
		
		
		public RemoveInventoryTransactionCommand(ConnectionInfo connectionInfo, int inventoryTransactionId)
		: base(connectionInfo)
		{
			this.InventoryTransactionId = inventoryTransactionId;
			
		}
	}
}

