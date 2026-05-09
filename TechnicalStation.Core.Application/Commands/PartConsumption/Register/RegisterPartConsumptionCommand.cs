using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.Commands.PartConsumption.Register
{
	public class RegisterPartConsumptionCommand : CommandBase
	{
		public int StockLevelId { get; }
		public int PartId { get; }
		public int WorkId { get; }
		public int PartReservationId { get; }
		public int Quantity { get; }
		public DateTime ConsumedAt { get; }
		public int WorkerId { get; }
		public decimal UnitCost { get; }
		public string Notes { get; }
		public int InventoryTransactionId { get; }
		
		
		public RegisterPartConsumptionCommand(ConnectionInfo connectionInfo, int stockLevelId, int partId, int workId, int partReservationId, int quantity, DateTime consumedAt, int workerId, decimal unitCost, string notes, int inventoryTransactionId)
		: base(connectionInfo)
		{
			this.StockLevelId = stockLevelId;
			this.PartId = partId;
			this.WorkId = workId;
			this.PartReservationId = partReservationId;
			this.Quantity = quantity;
			this.ConsumedAt = consumedAt;
			this.WorkerId = workerId;
			this.UnitCost = unitCost;
			this.Notes = notes;
			this.InventoryTransactionId = inventoryTransactionId;
			
		}
	}
}

