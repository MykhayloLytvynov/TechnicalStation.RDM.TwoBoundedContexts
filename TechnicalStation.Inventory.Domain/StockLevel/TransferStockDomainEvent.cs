using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.StockLevel
{
	public class TransferStockDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int Quantity { get; }
		public int TargetLocationId { get; }
		public int NewAvailableQuantity { get; }
		
		
		public TransferStockDomainEvent(int id, DateTime modifyTime, int quantity, int targetLocationId, int newAvailableQuantity)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Quantity = quantity;
			this.TargetLocationId = targetLocationId;
			this.NewAvailableQuantity = newAvailableQuantity;
			
		}
	}
}

