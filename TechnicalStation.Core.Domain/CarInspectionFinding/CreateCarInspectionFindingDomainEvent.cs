using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspectionFinding
{
	public class CreateCarInspectionFindingDomainEvent : DomainEventBase
	{
		public int CarInspectionTaskId { get; }
		public string Component { get; }
		public ComponentCondition ComponentCondition { get; }
		public string Notes { get; }
		public string Measurements { get; }
		
		
		public CreateCarInspectionFindingDomainEvent(int carInspectionTaskId, string component, ComponentCondition componentCondition, string notes, string measurements)
		{
			this.CarInspectionTaskId = carInspectionTaskId;
			this.Component = component;
			this.ComponentCondition = componentCondition;
			this.Notes = notes;
			this.Measurements = measurements;
			
		}
	}
}

