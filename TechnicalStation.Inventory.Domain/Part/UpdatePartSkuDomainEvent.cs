using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.Part
{
	public class UpdatePartSkuDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string Sku { get; }
		
		
		public UpdatePartSkuDomainEvent(int id, DateTime modifyTime, string sku)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Sku = sku;
			
		}
	}
}

