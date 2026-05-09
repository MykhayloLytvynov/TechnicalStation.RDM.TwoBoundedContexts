using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspection
{
	public class UpdateCarInspectionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string CustomerConcerns { get; }
		public CarInspectionType CarInspectionType { get; }
		
		
		public UpdateCarInspectionDomainEvent(int id, DateTime modifyTime, string customerConcerns, CarInspectionType carInspectionType)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.CustomerConcerns = customerConcerns;
			this.CarInspectionType = carInspectionType;
			
		}
	}
}

