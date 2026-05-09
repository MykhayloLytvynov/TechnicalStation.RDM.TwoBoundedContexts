using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Supplier
{
	public class UpdateSupplierWebsiteDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string Website { get; }
		
		
		public UpdateSupplierWebsiteDomainEvent(int id, DateTime modifyTime, string website)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Website = website;
			
		}
	}
}

