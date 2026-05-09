using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.LinkToWork
{
	public class LinkToWorkInventoryTransactionCommand : CommandBase
	{
		public int InventoryTransactionId { get; }
		public int WorkId { get; }
		public DateTime ModifyTime { get; }
		
		
		public LinkToWorkInventoryTransactionCommand(ConnectionInfo connectionInfo, int inventoryTransactionId, int workId, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.InventoryTransactionId = inventoryTransactionId;
			this.WorkId = workId;
			this.ModifyTime = modifyTime;
			
		}
	}
}

