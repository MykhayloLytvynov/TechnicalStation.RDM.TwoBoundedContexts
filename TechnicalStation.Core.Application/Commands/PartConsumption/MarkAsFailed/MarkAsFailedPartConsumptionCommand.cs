using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.PartConsumption;

namespace TechnicalStation.Core.Application.Commands.PartConsumption.MarkAsFailed
{
	public class MarkAsFailedPartConsumptionCommand : CommandBase
	{
		public int PartConsumptionId { get; }
		public string FailureReason { get; }
		public DateTime ModifyTime { get; }
		
		
		public MarkAsFailedPartConsumptionCommand(ConnectionInfo connectionInfo, int partConsumptionId, string failureReason, DateTime modifyTime)
		: base(connectionInfo)
		{
			this.PartConsumptionId = partConsumptionId;
			this.FailureReason = failureReason;
			this.ModifyTime = modifyTime;
			
		}
	}
}

