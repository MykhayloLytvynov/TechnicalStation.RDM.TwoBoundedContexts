using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.Commands.PartConsumption.Confirm
{
	public class ConfirmPartConsumptionCommand : CommandBase
	{
		public int PartConsumptionId { get; }
		public DateTime ConfirmedAt { get; }
		public int InventoryTransactionId { get; }
		public DateTime ModifyTime { get; }
		
		
		public ConfirmPartConsumptionCommand(ConnectionInfo connectionInfo, int partConsumptionId, DateTime confirmedAt, int inventoryTransactionId, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.PartConsumptionId = partConsumptionId;
			this.ConfirmedAt = confirmedAt;
			this.InventoryTransactionId = inventoryTransactionId;
			this.ModifyTime = modifyTime;
			
		}
	}
}

