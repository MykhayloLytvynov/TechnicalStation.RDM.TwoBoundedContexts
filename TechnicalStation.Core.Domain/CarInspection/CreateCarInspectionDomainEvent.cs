using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.CarInspection
{
	public class CreateCarInspectionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int OrderId { get; }
		public string IssueDescription { get; }
		public string CustomerConcerns { get; }
		
		
		public CreateCarInspectionDomainEvent(int id, DateTime modifyTime, int OrderId, string IssueDescription, string CustomerConcerns)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.OrderId = OrderId;
			this.IssueDescription = IssueDescription;
			this.CustomerConcerns = CustomerConcerns;
			
		}
	}
}

