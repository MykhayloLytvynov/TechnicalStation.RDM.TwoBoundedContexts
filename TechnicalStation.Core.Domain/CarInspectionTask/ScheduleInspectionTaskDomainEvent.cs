using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspectionTask
{
	public class ScheduleInspectionTaskDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public DateTime ScheduleDateTime { get; }
		
		
		public ScheduleInspectionTaskDomainEvent(int id, DateTime modifyTime, DateTime scheduleDateTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.ScheduleDateTime = scheduleDateTime;
			
		}
	}
}

