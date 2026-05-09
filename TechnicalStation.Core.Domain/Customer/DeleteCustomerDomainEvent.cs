using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.Customer
{
	public class DeleteCustomerDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string FirstName { get; }
		public string LastName { get; }
		
		
		public DeleteCustomerDomainEvent(int id, DateTime modifyTime, string firstName, string lastName)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.FirstName = firstName;
			this.LastName = lastName;
			
		}
	}
}

