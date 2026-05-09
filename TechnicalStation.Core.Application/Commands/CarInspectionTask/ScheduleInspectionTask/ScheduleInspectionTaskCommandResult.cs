using System;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.ScheduleInspectionTask
{
	public class ScheduleInspectionTaskCommandResult
	{
		public int CarInspectionTaskId { get; }
		public DateTime ModifyTime { get; }
		public DateTime ScheduledDateTime { get; }
		
		
		public ScheduleInspectionTaskCommandResult(int carInspectionTaskId, DateTime modifyTime, DateTime scheduledDateTime)
		{
			this.CarInspectionTaskId = carInspectionTaskId;
			this.ModifyTime = modifyTime;
			this.ScheduledDateTime = scheduledDateTime;
			
		}
	}
}

