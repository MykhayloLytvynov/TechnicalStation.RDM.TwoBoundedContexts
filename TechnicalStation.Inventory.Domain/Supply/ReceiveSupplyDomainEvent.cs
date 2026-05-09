using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Supply
{
	public class ReceiveSupplyDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public DateTime ActualDeliveryDate { get; }
		
		
		public ReceiveSupplyDomainEvent(int id, DateTime modifyTime, DateTime actualDeliveryDate)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.ActualDeliveryDate = actualDeliveryDate;
			
		}
	}
}

