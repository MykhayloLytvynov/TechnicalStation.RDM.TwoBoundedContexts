using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.StockLevel;

namespace TechnicalStation.Inventory.Application.Commands.StockLevel.Register
{
	public class RegisterStockLevelCommand : CommandBase
	{
		public int PartId { get; }
		public int SupplyItemId { get; }
		public int LocationId { get; }
		public int InitialQuantity { get; }
		
		
		public RegisterStockLevelCommand(ConnectionInfo connectionInfo, int partId, int supplyItemId, int locationId, int initialQuantity)
		: base(connectionInfo)
		{
			this.PartId = partId;
			this.SupplyItemId = supplyItemId;
			this.LocationId = locationId;
			this.InitialQuantity = initialQuantity;
			
		}
	}
}

