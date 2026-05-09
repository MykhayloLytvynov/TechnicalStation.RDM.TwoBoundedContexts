using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspectionTask
{
	public class StartInspectionTaskDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public DateTime ActualStartDateTime { get; }
		
		
		public StartInspectionTaskDomainEvent(int id, DateTime modifyTime, DateTime actualStartDateTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.ActualStartDateTime = actualStartDateTime;
			
		}
	}
}

