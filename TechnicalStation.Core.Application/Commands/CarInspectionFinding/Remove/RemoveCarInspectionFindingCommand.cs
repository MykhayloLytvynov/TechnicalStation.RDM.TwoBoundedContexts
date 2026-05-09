using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.CarInspectionFinding;

namespace TechnicalStation.Core.Application.Commands.CarInspectionFinding.Remove
{
	public class RemoveCarInspectionFindingCommand : CommandBase
	{
		public int CarInspectionFindingId { get; }
		public int CarInspectionTaskId { get; }
		
		
		public RemoveCarInspectionFindingCommand(ConnectionInfo connectionInfo, int carInspectionFindingId, int carInspectionTaskId)
		: base(connectionInfo)
		{
			this.CarInspectionFindingId = carInspectionFindingId;
			this.CarInspectionTaskId = carInspectionTaskId;
			
		}
	}
}

