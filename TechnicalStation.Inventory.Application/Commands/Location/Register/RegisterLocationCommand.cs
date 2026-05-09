using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Commands.Location.Register
{
	public class RegisterLocationCommand : CommandBase
	{
		public string Code { get; }
		public string Name { get; }
		public string Description { get; }
		public LocationType LocationType { get; }
		public string Address { get; }
		public bool IsActive { get; }
		
		
		public RegisterLocationCommand(ConnectionInfo connectionInfo, string code, string name, string description, LocationType locationType, string address, bool isActive)
		: base(connectionInfo)
		{
			this.Code = code;
			this.Name = name;
			this.Description = description;
			this.LocationType = locationType;
			this.Address = address;
			this.IsActive = isActive;
			
		}
	}
}

