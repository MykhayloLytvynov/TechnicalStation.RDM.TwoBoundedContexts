using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspectionTask
{
	public class UpdateCarInspectionTaskRequiredExpertiseDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string RequiredExpertise { get; }
		
		
		public UpdateCarInspectionTaskRequiredExpertiseDomainEvent(int id, DateTime modifyTime, string requiredExpertise)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.RequiredExpertise = requiredExpertise;
			
		}
	}
}

