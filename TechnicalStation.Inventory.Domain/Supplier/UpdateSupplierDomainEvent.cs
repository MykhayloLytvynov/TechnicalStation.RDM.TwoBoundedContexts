using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Supplier
{
	public class UpdateSupplierDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string Name { get; }
		public string ContactPerson { get; }
		
		
		public UpdateSupplierDomainEvent(int id, DateTime modifyTime, string name, string contactPerson)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Name = name;
			this.ContactPerson = contactPerson;
			
		}
	}
}

