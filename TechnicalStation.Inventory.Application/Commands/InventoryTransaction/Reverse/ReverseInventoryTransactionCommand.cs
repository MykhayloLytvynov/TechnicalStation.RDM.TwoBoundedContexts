using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Reverse
{
	public class ReverseInventoryTransactionCommand : CommandBase
	{
		public int InventoryTransactionId { get; }
		public int ReversingTransactionId { get; }
		public string Reason { get; }
		public DateTime ReversedAt { get; }
		public DateTime ModifyTime { get; }
		
		
		public ReverseInventoryTransactionCommand(ConnectionInfo connectionInfo, int inventoryTransactionId, int reversingTransactionId, string reason, DateTime reversedAt, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.InventoryTransactionId = inventoryTransactionId;
			this.ReversingTransactionId = reversingTransactionId;
			this.Reason = reason;
			this.ReversedAt = reversedAt;
			this.ModifyTime = modifyTime;
			
		}
	}
}

