using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.Customer
{
	public class UpdateCustomerAddressDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string Address { get; }
		
		
		public UpdateCustomerAddressDomainEvent(int id, DateTime modifyTime, string address)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Address = address;
			
		}
	}
}

