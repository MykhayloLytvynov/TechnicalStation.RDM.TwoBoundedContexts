using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Supplier
{
	public class UpdateSupplierPhoneNumberDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string PhoneNumber { get; }
		
		
		public UpdateSupplierPhoneNumberDomainEvent(int id, DateTime modifyTime, string phoneNumber)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.PhoneNumber = phoneNumber;
			
		}
	}
}

