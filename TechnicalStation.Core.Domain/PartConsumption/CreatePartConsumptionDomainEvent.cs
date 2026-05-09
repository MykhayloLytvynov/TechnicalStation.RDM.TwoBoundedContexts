using System;
using Common.Domain.Events;

namespace TechnicalStation.Core.Domain.PartConsumption
{
	public class CreatePartConsumptionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public int StockLevelId { get; }
		public int WorkId { get; }
		public int PartId { get; }
		public int Quantity { get; }
		public decimal UnitCost { get; }
		public int WorkerId { get; }
		public int InventoryTransactionId { get; }
		
		
		public CreatePartConsumptionDomainEvent(int id, DateTime modifyTime, int stockLevelId, int workId, int partId, int quantity, decimal unitCost, int workerId, int inventoryTransactionId)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.StockLevelId = stockLevelId;
			this.WorkId = workId;
			this.PartId = partId;
			this.Quantity = quantity;
			this.UnitCost = unitCost;
			this.WorkerId = workerId;
			this.InventoryTransactionId = inventoryTransactionId;
			
		}
	}
}

