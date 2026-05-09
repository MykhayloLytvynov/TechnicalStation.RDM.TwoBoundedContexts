using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.SupplyItem
{
	public class DeleteSupplyItemDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public DeleteSupplyItemDomainEvent(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

