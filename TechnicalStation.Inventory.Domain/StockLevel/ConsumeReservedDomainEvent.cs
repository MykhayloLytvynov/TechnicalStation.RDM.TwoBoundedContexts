using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.StockLevel
{
	public class ConsumeReservedDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int Quantity { get; }
		public int NewAvailableQuantity { get; }
		public int NewReservedQuantity { get; }
		
		
		public ConsumeReservedDomainEvent(int id, DateTime modifyTime, int quantity, int newAvailableQuantity, int newReservedQuantity)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Quantity = quantity;
			this.NewAvailableQuantity = newAvailableQuantity;
			this.NewReservedQuantity = newReservedQuantity;
			
		}
	}
}

