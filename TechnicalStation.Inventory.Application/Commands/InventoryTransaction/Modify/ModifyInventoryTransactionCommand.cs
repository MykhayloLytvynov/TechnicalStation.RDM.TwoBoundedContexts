using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Modify
{
	public class ModifyInventoryTransactionCommand : CommandBase
	{
		public int InventoryTransactionId { get; }
		public string Notes { get; }
		public DateTime ModifyTime { get; }
		
		
		public ModifyInventoryTransactionCommand(ConnectionInfo connectionInfo, int inventoryTransactionId, string notes, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.InventoryTransactionId = inventoryTransactionId;
			this.Notes = notes;
			this.ModifyTime = modifyTime;
			
		}
	}
}

