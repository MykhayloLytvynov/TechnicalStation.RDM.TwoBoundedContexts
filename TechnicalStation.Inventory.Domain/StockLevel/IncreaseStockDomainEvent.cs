using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.StockLevel
{
	public class IncreaseStockDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int Quantity { get; }
		public int NewAvailableQuantity { get; }
		
		
		public IncreaseStockDomainEvent(int id, DateTime modifyTime, int quantity, int newAvailableQuantity)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Quantity = quantity;
			this.NewAvailableQuantity = newAvailableQuantity;
			
		}
	}
}

