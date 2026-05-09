using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Commands.Location.Remove
{
	public class RemoveLocationCommand : CommandBase
	{
		public int LocationId { get; }
		
		
		public RemoveLocationCommand(ConnectionInfo connectionInfo, int locationId)
		: base(connectionInfo)
		{
			this.LocationId = locationId;
			
		}
	}
}

