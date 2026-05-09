using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Part
{
	public class ActivatePartDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public ActivatePartDomainEvent(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

