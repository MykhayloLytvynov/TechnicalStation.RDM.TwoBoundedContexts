using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Supplier
{
	public class UpdateSupplierEmailDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string Email { get; }
		
		
		public UpdateSupplierEmailDomainEvent(int id, DateTime modifyTime, string email)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Email = email;
			
		}
	}
}

