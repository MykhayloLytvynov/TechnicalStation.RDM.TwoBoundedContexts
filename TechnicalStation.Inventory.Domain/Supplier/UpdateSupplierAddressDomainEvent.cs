using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Supplier
{
	public class UpdateSupplierAddressDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string Address { get; }
		
		
		public UpdateSupplierAddressDomainEvent(int id, DateTime modifyTime, string address)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Address = address;
			
		}
	}
}

