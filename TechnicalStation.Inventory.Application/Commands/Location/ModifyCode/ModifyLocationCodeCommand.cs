using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Location;

namespace TechnicalStation.Inventory.Application.Commands.Location.ModifyCode
{
	public class ModifyLocationCodeCommand : CommandBase
	{
		public int LocationId { get; }
		public string Code { get; }
		public DateTime ModifyTime { get; }
		
		
		public ModifyLocationCodeCommand(ConnectionInfo connectionInfo, int locationId, string code, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.LocationId = locationId;
			this.Code = code;
			this.ModifyTime = modifyTime;
			
		}
	}
}

