using System;
using Common.Application.Configuration;
using Common.Application.Configuration.Commands;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.ScheduleInspectionTask
{
	public class ScheduleInspectionTaskCommand : CommandBase
	{
		public int CarInspectionTaskId { get; }
		public DateTime ScheduledDateTime { get; }
		public DateTime TimeStamp { get; }
		
		
		public ScheduleInspectionTaskCommand(ConnectionInfo connectionInfo, int carInspectionTaskId, DateTime scheduledDateTime, DateTime timeStamp)
		: base(connectionInfo)
		{
			this.CarInspectionTaskId = carInspectionTaskId;
			this.ScheduledDateTime = scheduledDateTime;
			this.TimeStamp = timeStamp;
			
		}
	}
}

