using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.FinishInspectionTask
{
	public class FinishInspectionTaskCommand : CommandBase
	{
		public int CarInspectionTaskId { get; }
		public DateTime ActualFinishDateTime { get; }
		public DateTime TimeStamp { get; }
		
		
		public FinishInspectionTaskCommand(ConnectionInfo connectionInfo, int carInspectionTaskId, DateTime actualFinishDateTime, DateTime timeStamp)
		: base(connectionInfo)
		{
			this.CarInspectionTaskId = carInspectionTaskId;
			this.ActualFinishDateTime = actualFinishDateTime;
			this.TimeStamp = timeStamp;
			
		}
	}
}

