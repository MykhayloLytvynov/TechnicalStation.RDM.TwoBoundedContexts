using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Inventory.Domain.Part;

namespace TechnicalStation.Inventory.Application.Commands.Part.Remove
{
	public class RemovePartCommand : CommandBase
	{
		public int PartId { get; }
		
		
		public RemovePartCommand(ConnectionInfo connectionInfo, int partId)
		: base(connectionInfo)
		{
			this.PartId = partId;
			
		}
	}
}

