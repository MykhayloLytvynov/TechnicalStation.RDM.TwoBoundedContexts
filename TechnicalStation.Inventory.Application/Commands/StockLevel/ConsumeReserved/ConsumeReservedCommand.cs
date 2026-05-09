using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel.ConsumeReserved
{
	public class ConsumeReservedCommand : CommandBase
	{
		public int StockLevelId { get; }
		public int Quantity { get; }
		public DateTime ModifyTime { get; }
		
		
		public ConsumeReservedCommand(ConnectionInfo connectionInfo, int stockLevelId, int quantity, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.StockLevelId = stockLevelId;
			this.Quantity = quantity;
			this.ModifyTime = modifyTime;
			
		}
	}
}

