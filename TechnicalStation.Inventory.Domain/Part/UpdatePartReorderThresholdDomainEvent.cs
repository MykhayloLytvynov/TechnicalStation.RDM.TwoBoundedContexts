using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Part
{
	public class UpdatePartReorderThresholdDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int ReorderThreshold { get; }
		
		
		public UpdatePartReorderThresholdDomainEvent(int id, DateTime modifyTime, int reorderThreshold)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.ReorderThreshold = reorderThreshold;
			
		}
	}
}

