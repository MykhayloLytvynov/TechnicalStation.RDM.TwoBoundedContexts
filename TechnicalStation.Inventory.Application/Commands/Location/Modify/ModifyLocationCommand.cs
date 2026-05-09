using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Commands.Location.Modify
{
	public class ModifyLocationCommand : CommandBase
	{
		public int LocationId { get; }
		public string Name { get; }
		public string Description { get; }
		public string Address { get; }
		public DateTime ModifyTime { get; }
		
		
		public ModifyLocationCommand(ConnectionInfo connectionInfo, int locationId, string name, string description, string address, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.LocationId = locationId;
			this.Name = name;
			this.Description = description;
			this.Address = address;
			this.ModifyTime = modifyTime;
			
		}
	}
}

