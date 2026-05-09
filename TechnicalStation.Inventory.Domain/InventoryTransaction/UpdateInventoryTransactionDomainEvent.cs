using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.InventoryTransaction
{
	public class UpdateInventoryTransactionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public string Notes { get; }
		
		
		public UpdateInventoryTransactionDomainEvent(int id, DateTime modifyTime, string notes)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.Notes = notes;
			
		}
	}
}

