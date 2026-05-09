using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspection
{
	public class DeleteCarInspectionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		
		
		public DeleteCarInspectionDomainEvent(int id, DateTime modifyTime)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			
		}
	}
}

