using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.InventoryTransaction
{
	public class MarkAsFailedInventoryTransactionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int StockLevelId { get; }
		public int Quantity { get; }
		public string FailureReason { get; }
		
		
		public MarkAsFailedInventoryTransactionDomainEvent(int id, DateTime modifyTime, int stockLevelId, int quantity, string failureReason)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.StockLevelId = stockLevelId;
			this.Quantity = quantity;
			this.FailureReason = failureReason;
			
		}
	}
}

