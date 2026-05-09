using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.PartConsumption
{
	public class DeletePartConsumptionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public DeletePartConsumptionDomainEvent(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

