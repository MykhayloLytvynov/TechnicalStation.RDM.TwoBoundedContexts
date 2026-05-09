using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.InventoryTransaction
{
	public class ReverseInventoryTransactionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int StockLevelId { get; }
		public int Quantity { get; }
		public int ReversingTransactionId { get; }
		public string Reason { get; }
		
		
		public ReverseInventoryTransactionDomainEvent(int id, DateTime modifyTime, int stockLevelId, int quantity, int reversingTransactionId, string reason)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.StockLevelId = stockLevelId;
			this.Quantity = quantity;
			this.ReversingTransactionId = reversingTransactionId;
			this.Reason = reason;
			
		}
	}
}

