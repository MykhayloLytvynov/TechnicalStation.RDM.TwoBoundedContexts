using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspectionTask
{
	public class DeleteCarInspectionTaskDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public DeleteCarInspectionTaskDomainEvent(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

