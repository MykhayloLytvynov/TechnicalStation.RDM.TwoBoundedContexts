using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Commands.Location.Activate
{
	public class ActivateLocationCommand : CommandBase
	{
		public int LocationId { get; }
		public DateTime ModifyTime { get; }
		
		
		public ActivateLocationCommand(ConnectionInfo connectionInfo, int locationId, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.LocationId = locationId;
			this.ModifyTime = modifyTime;
			
		}
	}
}

