using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.SupplyItem
{
	public class ReceiveSupplyItemQuantityDomainEvent : DomainEventBase
	{
		public int SupplyItemId { get; }
		public DateTime ModifyTime { get; }
		public int QuantityReceived { get; }
		
		
		public ReceiveSupplyItemQuantityDomainEvent(int supplyItemId, DateTime modifyTime, int quantityReceived)
		{
			this.SupplyItemId = supplyItemId;
			this.ModifyTime = modifyTime;
			this.QuantityReceived = quantityReceived;
			
		}
	}
}

