using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Supply;

namespace TechnicalStation.Inventory.Application.Commands.Supply.Remove
{
	public class RemoveSupplyCommand : CommandBase
	{
		public int SupplyId { get; }
		
		
		public RemoveSupplyCommand(ConnectionInfo connectionInfo, int supplyId)
		: base(connectionInfo)
		{
			this.SupplyId = supplyId;
			
		}
	}
}

