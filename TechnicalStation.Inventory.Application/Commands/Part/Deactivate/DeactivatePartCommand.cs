using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part.Deactivate
{
	public class DeactivatePartCommand : CommandBase
	{
		public int PartId { get; }
		public DateTime ModifyTime { get; }
		
		
		public DeactivatePartCommand(ConnectionInfo connectionInfo, int partId, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.PartId = partId;
			this.ModifyTime = modifyTime;
			
		}
	}
}

