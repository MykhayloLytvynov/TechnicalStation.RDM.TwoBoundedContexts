using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.Commands.PartConsumption.Remove
{
	public class RemovePartConsumptionCommand : CommandBase
	{
		public int PartConsumptionId { get; }
		
		
		public RemovePartConsumptionCommand(ConnectionInfo connectionInfo, int partConsumptionId)
		: base(connectionInfo)
		{
			this.PartConsumptionId = partConsumptionId;
			
		}
	}
}

