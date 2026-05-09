using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.InventoryTransaction
{
	public class LinkToWorkInventoryTransactionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int StockLevelId { get; }
		public int OldWorkId { get; }
		public int WorkId { get; }
		
		
		public LinkToWorkInventoryTransactionDomainEvent(int id, DateTime modifyTime, int stockLevelId, int oldWorkId, int workId)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.StockLevelId = stockLevelId;
			this.OldWorkId = oldWorkId;
			this.WorkId = workId;
			
		}
	}
}

