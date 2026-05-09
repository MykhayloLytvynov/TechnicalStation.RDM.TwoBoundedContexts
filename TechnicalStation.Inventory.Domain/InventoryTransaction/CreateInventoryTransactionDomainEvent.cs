using System;
using Common.Domain.Events;

namespace TechnicalStation.Inventory.Domain.InventoryTransaction
{
	public class CreateInventoryTransactionDomainEvent : DomainEventBase
	{
		public int Id { get; }
		public DateTime ModifyTime { get; }
		public InventoryTransactionType TransactionType { get; }
		public int StockLevelId { get; }
		public int Quantity { get; }
		public int WorkId { get; }
		public decimal UnitCost { get; }
		public int WorkerId { get; }
		
		
		public CreateInventoryTransactionDomainEvent(int id, DateTime modifyTime, InventoryTransactionType transactionType, int stockLevelId, int quantity, int workId, decimal unitCost, int workerId)
		{
			this.Id = id;
			this.ModifyTime = modifyTime;
			this.TransactionType = transactionType;
			this.StockLevelId = stockLevelId;
			this.Quantity = quantity;
			this.WorkId = workId;
			this.UnitCost = unitCost;
			this.WorkerId = workerId;
			
		}
	}
}

