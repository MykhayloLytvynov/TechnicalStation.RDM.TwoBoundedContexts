using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Supply
{
	public class ScheduleSupplyDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public DateTime ScheduledDeliveryDate { get; }
		
		
		public ScheduleSupplyDomainEvent(int id, DateTime modifyTime, DateTime scheduledDeliveryDate)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.ScheduledDeliveryDate = scheduledDeliveryDate;
			
		}
	}
}

