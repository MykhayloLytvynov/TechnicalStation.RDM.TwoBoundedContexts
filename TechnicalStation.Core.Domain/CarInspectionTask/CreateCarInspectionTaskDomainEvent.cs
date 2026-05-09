using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspectionTask
{
	public class CreateCarInspectionTaskDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int CarInspectionId { get; }
		public int WorkerId { get; }
		public string CarSystem { get; }
		public string CarSubSystem { get; }
		public string RequiredExpertise { get; }
		
		
		public CreateCarInspectionTaskDomainEvent(int id, DateTime modifyTime, int carInspectionId, int workerId, string carSystem, string carSubSystem, string requiredExpertise)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.CarInspectionId = carInspectionId;
			this.WorkerId = workerId;
			this.CarSystem = carSystem;
			this.CarSubSystem = carSubSystem;
			this.RequiredExpertise = requiredExpertise;
			
		}
	}
}

