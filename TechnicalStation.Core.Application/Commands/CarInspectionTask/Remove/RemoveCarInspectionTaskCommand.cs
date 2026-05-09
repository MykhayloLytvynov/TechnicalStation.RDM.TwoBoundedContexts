using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.Remove
{
	public class RemoveCarInspectionTaskCommand : CommandBase
	{
		public int CarInspectionTaskId { get; }
		
		
		public RemoveCarInspectionTaskCommand(ConnectionInfo connectionInfo, int carInspectionTaskId)
		: base(connectionInfo)
		{
			this.CarInspectionTaskId = carInspectionTaskId;
			
		}
	}
}

