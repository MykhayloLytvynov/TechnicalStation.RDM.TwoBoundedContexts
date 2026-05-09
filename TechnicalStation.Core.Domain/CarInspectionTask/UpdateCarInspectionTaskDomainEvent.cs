using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspectionTask
{
	public class UpdateCarInspectionTaskDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string CarSystem { get; }
		public string CarSubSystem { get; }
		
		
		public UpdateCarInspectionTaskDomainEvent(int id, DateTime modifyTime, string carSystem, string carSubSystem)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.CarSystem = carSystem;
			this.CarSubSystem = carSubSystem;
			
		}
	}
}

