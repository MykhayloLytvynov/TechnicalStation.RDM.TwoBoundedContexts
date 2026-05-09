using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspectionTask
{
	public class UpdateCarInspectionTaskWorkerIdDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int WorkerId { get; }
		
		
		public UpdateCarInspectionTaskWorkerIdDomainEvent(int id, DateTime modifyTime, int workerId)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.WorkerId = workerId;
			
		}
	}
}

