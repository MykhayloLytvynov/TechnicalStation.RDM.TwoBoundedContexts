using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.StockLevel
{
	public class ReleaseReservationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int Quantity { get; }
		public int NewReservedQuantity { get; }
		
		
		public ReleaseReservationDomainEvent(int id, DateTime modifyTime, int quantity, int newReservedQuantity)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Quantity = quantity;
			this.NewReservedQuantity = newReservedQuantity;
			
		}
	}
}

