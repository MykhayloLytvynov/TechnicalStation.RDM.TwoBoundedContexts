using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.Customer
{
	public class UpdateServiceCustomerConcernsDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string CustomerConcerns { get; }
		
		
		public UpdateServiceCustomerConcernsDomainEvent(int id, DateTime modifyTime, string customerConcerns)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.CustomerConcerns = customerConcerns;
			
		}
	}
}

