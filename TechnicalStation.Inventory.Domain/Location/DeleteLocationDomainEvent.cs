using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Location
{
	public class DeleteLocationDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public DeleteLocationDomainEvent(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

