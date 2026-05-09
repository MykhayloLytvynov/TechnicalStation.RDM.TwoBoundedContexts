using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.Customer
{
	public class UpdateServiceOrderCustomerIssueDescriptionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string CustomerIssueDescription { get; }
		
		
		public UpdateServiceOrderCustomerIssueDescriptionDomainEvent(int id, DateTime modifyTime, string customerIssueDescription)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.CustomerIssueDescription = customerIssueDescription;
			
		}
	}
}

