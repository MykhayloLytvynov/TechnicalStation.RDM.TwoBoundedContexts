using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.Customer
{
	public class UpdateCustomerDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string FirstName { get; }
		public string LastName { get; }
		public DateTime DateOfBirth { get; }
		
		
		public UpdateCustomerDomainEvent(int id, DateTime modifyTime, string firstName, string lastName, DateTime dateOfBirth)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.FirstName = firstName;
			this.LastName = lastName;
			this.DateOfBirth = dateOfBirth;
			
		}
	}
}

