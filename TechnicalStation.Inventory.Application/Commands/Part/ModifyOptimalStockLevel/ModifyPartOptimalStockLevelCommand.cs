using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part.ModifyOptimalStockLevel
{
	public class ModifyPartOptimalStockLevelCommand : CommandBase
	{
		public int PartId { get; }
		public int OptimalStockLevel { get; }
		public DateTime ModifyTime { get; }
		
		
		public ModifyPartOptimalStockLevelCommand(ConnectionInfo connectionInfo, int partId, int optimalStockLevel, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.PartId = partId;
			this.OptimalStockLevel = optimalStockLevel;
			this.ModifyTime = modifyTime;
			
		}
	}
}

