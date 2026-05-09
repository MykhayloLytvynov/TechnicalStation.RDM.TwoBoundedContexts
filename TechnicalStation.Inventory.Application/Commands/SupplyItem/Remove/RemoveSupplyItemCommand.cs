using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.SupplyItem;

namespace TechnicalStation.Inventory.Application.Commands.SupplyItem.Remove
{
	public class RemoveSupplyItemCommand : CommandBase
	{
		public int SupplyItemId { get; }
		public int SupplyId { get; }
		
		
		public RemoveSupplyItemCommand(ConnectionInfo connectionInfo, int supplyItemId, int supplyId)
		: base(connectionInfo)
		{
			this.SupplyItemId = supplyItemId;
			this.SupplyId = supplyId;
			
		}
	}
}

