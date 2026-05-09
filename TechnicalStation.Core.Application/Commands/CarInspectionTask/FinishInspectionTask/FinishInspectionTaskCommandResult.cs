using System;
using TechnicalStation.Core.Domain.CarInspectionTask;

namespace TechnicalStation.Core.Application.Commands.CarInspectionTask.FinishInspectionTask
{
	public class FinishInspectionTaskCommandResult
	{
		public int CarInspectionTaskId { get; }
		public DateTime ActualFinishDateTime { get; }
		public DateTime ModifyTime { get; }
		
		
		public FinishInspectionTaskCommandResult(int carInspectionTaskId, DateTime actualFinishDateTime, DateTime modifyTime)
		{
			this.CarInspectionTaskId = carInspectionTaskId;
			this.ActualFinishDateTime = actualFinishDateTime;
			this.ModifyTime = modifyTime;
			
		}
	}
}

