using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.PartReservation
{
	public class UpdatePartReservationDomainEvent : DomainEventBase
	{
		public string Description { get; }
		
		
		public UpdatePartReservationDomainEvent(string description)
		{
			this.Description = description;
			
		}
	}
}

