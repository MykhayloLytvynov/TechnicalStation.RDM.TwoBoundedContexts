using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspectionTask
{
	public class FinishInspectionTaskDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public DateTime ActualFinishDateTime { get; }
		
		
		public FinishInspectionTaskDomainEvent(int id, DateTime modifyTime, DateTime actualFinishDateTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.ActualFinishDateTime = actualFinishDateTime;
			
		}
	}
}

