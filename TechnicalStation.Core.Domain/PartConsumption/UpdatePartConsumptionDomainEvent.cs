using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.PartConsumption
{
	public class UpdatePartConsumptionDomainEvent : DomainEventBase
	{
		public string Notes { get; }
		
		
		public UpdatePartConsumptionDomainEvent(string notes)
		{
			this.Notes = notes;
			
		}
	}
}

