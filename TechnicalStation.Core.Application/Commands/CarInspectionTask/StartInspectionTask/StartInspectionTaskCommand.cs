using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.StartInspectionTask
{
	public class StartInspectionTaskCommand : CommandBase
	{
		public int CarInspectionTaskId { get; }
		public DateTime ActualStartDateTime { get; }
		public DateTime TimeStamp { get; }
		
		
		public StartInspectionTaskCommand(ConnectionInfo connectionInfo, int carInspectionTaskId, DateTime actualStartDateTime, DateTime timeStamp)
		: base(connectionInfo)
		{
			this.CarInspectionTaskId = carInspectionTaskId;
			this.ActualStartDateTime = actualStartDateTime;
			this.TimeStamp = timeStamp;
			
		}
	}
}

