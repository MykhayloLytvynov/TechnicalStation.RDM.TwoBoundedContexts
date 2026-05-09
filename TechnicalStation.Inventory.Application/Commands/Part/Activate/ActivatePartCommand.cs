using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part.Activate
{
	public class ActivatePartCommand : CommandBase
	{
		public int PartId { get; }
		public DateTime ModifyTime { get; }
		
		
		public ActivatePartCommand(ConnectionInfo connectionInfo, int partId, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.PartId = partId;
			this.ModifyTime = modifyTime;
			
		}
	}
}

