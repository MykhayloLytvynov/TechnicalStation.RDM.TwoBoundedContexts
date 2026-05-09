using System;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.StartInspectionTask
{
	public class StartInspectionTaskCommandResult
	{
		public int CarInspectionTaskId { get; }
		public DateTime ActualStartDateTime { get; }
		public DateTime ModifyTime { get; }
		
		
		public StartInspectionTaskCommandResult(int carInspectionTaskId, DateTime actualStartDateTime, DateTime modifyTime)
		{
			this.CarInspectionTaskId = carInspectionTaskId;
			this.ActualStartDateTime = actualStartDateTime;
			this.ModifyTime = modifyTime;
			
		}
	}
}

