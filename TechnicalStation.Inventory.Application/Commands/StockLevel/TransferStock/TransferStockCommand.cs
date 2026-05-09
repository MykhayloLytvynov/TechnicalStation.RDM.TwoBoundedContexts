using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel.TransferStock
{
	public class TransferStockCommand : CommandBase
	{
		public int StockLevelId { get; }
		public int Quantity { get; }
		public int TargetLocationId { get; }
		public DateTime ModifyTime { get; }
		
		
		public TransferStockCommand(ConnectionInfo connectionInfo, int stockLevelId, int quantity, int targetLocationId, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.StockLevelId = stockLevelId;
			this.Quantity = quantity;
			this.TargetLocationId = targetLocationId;
			this.ModifyTime = modifyTime;
			
		}
	}
}

