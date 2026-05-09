using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Supply
{
	public class UpdateSupplyDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int SupplierId { get; }
		public DateTime ScheduledDeliveryDate { get; }
		
		
		public UpdateSupplyDomainEvent(int id, DateTime modifyTime, int supplierId, DateTime scheduledDeliveryDate)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.SupplierId = supplierId;
			this.ScheduledDeliveryDate = scheduledDeliveryDate;
			
		}
	}
}

