using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.PartConsumption
{
	public class ConfirmPartConsumptionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int StockLevelId { get; }
		public int WorkId { get; }
		public int Quantity { get; }
		public DateTime ConfirmedAt { get; }
		public int InventoryTransactionId { get; }
		
		
		public ConfirmPartConsumptionDomainEvent(int id, DateTime modifyTime, int stockLevelId, int workId, int quantity, DateTime confirmedAt, int inventoryTransactionId)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.StockLevelId = stockLevelId;
			this.WorkId = workId;
			this.Quantity = quantity;
			this.ConfirmedAt = confirmedAt;
			this.InventoryTransactionId = inventoryTransactionId;
			
		}
	}
}

