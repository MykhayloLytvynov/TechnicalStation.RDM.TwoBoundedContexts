using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.Customer
{
	public class CreateCustomerDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string FirstName { get; }
		public string LastName { get; }
		public DateTime DateOfBirth { get; }
		public int GenderId { get; }
		public string Address { get; }
		
		
		public CreateCustomerDomainEvent(int id, DateTime modifyTime, string firstName, string lastName, DateTime dateOfBirth, int genderId, string address)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.FirstName = firstName;
			this.LastName = lastName;
			this.DateOfBirth = dateOfBirth;
			this.GenderId = genderId;
			this.Address = address;
			
		}
	}
}

