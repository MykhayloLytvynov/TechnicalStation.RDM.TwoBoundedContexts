using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.InventoryTransaction;

namespace TechnicalStation.Inventory.Application.Commands.InventoryTransaction.Register
{
	public class RegisterInventoryTransactionCommand : CommandBase
	{
		public InventoryTransactionType TransactionType { get; }
		public int ReversedTransactionId { get; }
		public int StockLevelId { get; }
		public int Quantity { get; }
		public int WorkId { get; }
		public DateTime TransactionDate { get; }
		public decimal UnitCost { get; }
		public string Notes { get; }
		public int WorkerId { get; }
		
		
		public RegisterInventoryTransactionCommand(ConnectionInfo connectionInfo, InventoryTransactionType transactionType, int reversedTransactionId, int stockLevelId, int quantity, int workId, DateTime transactionDate, decimal unitCost, string notes, int workerId)
		: base(connectionInfo)
		{
			this.TransactionType = transactionType;
			this.ReversedTransactionId = reversedTransactionId;
			this.StockLevelId = stockLevelId;
			this.Quantity = quantity;
			this.WorkId = workId;
			this.TransactionDate = transactionDate;
			this.UnitCost = unitCost;
			this.Notes = notes;
			this.WorkerId = workerId;
			
		}
	}
}

