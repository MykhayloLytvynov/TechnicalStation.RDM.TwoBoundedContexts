using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspectionFinding
{
	public class DeleteCarInspectionFindingDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public DeleteCarInspectionFindingDomainEvent(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

