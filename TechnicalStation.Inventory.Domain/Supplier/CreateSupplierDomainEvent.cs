using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Supplier
{
	public class CreateSupplierDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string Name { get; }
		public string ContactPerson { get; }
		public string Address { get; }
		public string PhoneNumber { get; }
		public string Email { get; }
		public string Website { get; }
		
		
		public CreateSupplierDomainEvent(int id, DateTime modifyTime, string name, string contactPerson, string address, string phoneNumber, string email, string website)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Name = name;
			this.ContactPerson = contactPerson;
			this.Address = address;
			this.PhoneNumber = phoneNumber;
			this.Email = email;
			this.Website = website;
			
		}
	}
}

