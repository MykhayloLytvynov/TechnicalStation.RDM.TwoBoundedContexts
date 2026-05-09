using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.Commands.PartConsumption.Modify
{
	public class ModifyPartConsumptionCommand : CommandBase
	{
		public int PartConsumptionId { get; }
		public string Notes { get; }
		public DateTime ModifyTime { get; }
		
		
		public ModifyPartConsumptionCommand(ConnectionInfo connectionInfo, int partConsumptionId, string notes, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.PartConsumptionId = partConsumptionId;
			this.Notes = notes;
			this.ModifyTime = modifyTime;
			
		}
	}
}

