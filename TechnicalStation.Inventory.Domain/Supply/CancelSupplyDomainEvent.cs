using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Supply
{
	public class CancelSupplyDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public CancelSupplyDomainEvent(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

