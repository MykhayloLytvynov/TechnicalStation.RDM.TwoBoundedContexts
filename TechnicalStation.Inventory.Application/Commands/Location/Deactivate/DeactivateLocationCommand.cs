using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Commands.Location.Deactivate
{
	public class DeactivateLocationCommand : CommandBase
	{
		public int LocationId { get; }
		public DateTime ModifyTime { get; }
		
		
		public DeactivateLocationCommand(ConnectionInfo connectionInfo, int locationId, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.LocationId = locationId;
			this.ModifyTime = modifyTime;
			
		}
	}
}

