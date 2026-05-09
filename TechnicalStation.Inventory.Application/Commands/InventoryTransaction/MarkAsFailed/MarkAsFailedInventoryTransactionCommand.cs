using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.MarkAsFailed
{
	public class MarkAsFailedInventoryTransactionCommand : CommandBase
	{
		public int InventoryTransactionId { get; }
		public string FailureReason { get; }
		public DateTime ModifyTime { get; }
		
		
		public MarkAsFailedInventoryTransactionCommand(ConnectionInfo connectionInfo, int inventoryTransactionId, string failureReason, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.InventoryTransactionId = inventoryTransactionId;
			this.FailureReason = failureReason;
			this.ModifyTime = modifyTime;
			
		}
	}
}

