using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Location
{
	public class ActivateLocationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public ActivateLocationDomainEvent(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

