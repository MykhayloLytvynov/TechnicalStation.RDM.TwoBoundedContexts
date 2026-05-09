using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel.Remove
{
	public class RemoveStockLevelCommand : CommandBase
	{
		public int StockLevelId { get; }
		
		
		public RemoveStockLevelCommand(ConnectionInfo connectionInfo, int stockLevelId)
		: base(connectionInfo)
		{
			this.StockLevelId = stockLevelId;
			
		}
	}
}

